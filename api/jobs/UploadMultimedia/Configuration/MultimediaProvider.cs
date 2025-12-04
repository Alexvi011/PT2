// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Text.Json;
using Application.Abstractions.Providers;
using Domain.Shared.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace UploadMultimedia.Configuration;

internal sealed class MultimediaProvider(
    IOptions<MultimediaJobSetUp> options)
    : IMultimediaProvider
{
    private readonly MultimediaJobSetUp _fileOptions = options.Value;


    public string DirectoryPath(DirectoryKey directoryKey, string subdirectory = "")
    {
        string path = GetDefaultPath();

        if (string.IsNullOrWhiteSpace(path))
            return string.Empty;

        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);

        if (directoryKey == DirectoryKey.Root)
            return path.Replace("\\", "/");

        if (string.IsNullOrWhiteSpace(subdirectory))
            subdirectory = string.Empty;

        path = ToLower(Path.Combine(path, directoryKey.ToString(), subdirectory));

        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);

        return path.Replace("\\", "/");
    }

    public string ExternalPath(DirectoryKey directoryKey, string fileName, string subdirectory = "")
    {
        if (ExtensionAllowed(fileName))
            return string.Empty;

        string directoryPath = DirectoryPath(directoryKey, subdirectory);

        return string.IsNullOrWhiteSpace(directoryPath)
            ? string.Empty
            : Path.Combine(directoryPath, fileName).Replace("\\", "/");
    }

    public List<string> ExternalPaths(DirectoryKey directoryKey, string fileNamesJson)
    {
        if (string.IsNullOrWhiteSpace(fileNamesJson))
            return [];

        List<string> fileNames = JsonSerializer.Deserialize<List<string>>(fileNamesJson) ?? [];

        if (fileNames.Count == 0)
            return [];

        fileNames = fileNames.Select(file => ExternalPath(directoryKey, file)).ToList();

        return fileNames.TrueForAll(x => !string.IsNullOrWhiteSpace(x)) ? fileNames : [];
    }

    public string InternalPath(DirectoryKey directoryKey, string fileName, string subdirectory = "")
    {
        if (ExtensionAllowed(fileName))
            return string.Empty;

        string directoryPath = DirectoryPath(directoryKey, subdirectory);

        return string.IsNullOrWhiteSpace(directoryPath)
            ? string.Empty
            : Path.Combine(directoryPath, fileName).Replace("\\", "/");
    }

    public List<string> InternalPaths(DirectoryKey directoryKey, string fileNamesJson)
    {
        if (string.IsNullOrWhiteSpace(fileNamesJson))
            return [];

        List<string> fileNames = JsonSerializer.Deserialize<List<string>>(fileNamesJson) ?? [];

        if (fileNames.Count == 0)
            return [];

        fileNames = fileNames.Select(file => InternalPath(directoryKey, file)).ToList();

        return fileNames.TrueForAll(x => !string.IsNullOrWhiteSpace(x)) ? fileNames : [];
    }

    public bool IsImageFile(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return false;

        string extension = Path.GetExtension(fileName);

        if (string.IsNullOrWhiteSpace(extension))
            return false;

        return extension switch
        {
            ".png" or ".jpg" or ".jpeg" or ".webp" => true,
            _ => false
        };
    }

    public UploadFileKey Upload(IFormFile? file, DirectoryKey directoryKey, ref string fileName)
    {
        if (file == null)
            return UploadFileKey.Unknown;

        if (!ContentTypeAllowed(file.ContentType))
            return UploadFileKey.ContentTypeNotAllowed;

        if (!ExtensionAllowed(file.FileName))
            return UploadFileKey.ExtensionNotAllowed;

        string fileNameSource = $"{fileName}{ToLower(Path.GetExtension(file.FileName))}";

        string filePath = InternalPath(directoryKey, fileNameSource);

        FileStream stream = new(filePath, FileMode.Create);
        file.CopyTo(stream);

        stream.Dispose();

        fileName = fileNameSource;

        return File.Exists(filePath) ? UploadFileKey.Correct : UploadFileKey.Incorrect;
    }

    public void Delete(DirectoryKey directoryKey, string fileName, string subdirectory = "")
    {
        if (string.IsNullOrWhiteSpace(fileName) && string.IsNullOrWhiteSpace(subdirectory))
            return;

        if (string.IsNullOrWhiteSpace(fileName) && !string.IsNullOrWhiteSpace(subdirectory))
        {
            string directoryPath = DirectoryPath(directoryKey, subdirectory);

            if (!Directory.Exists(directoryPath))
                return;

            Directory.Delete(directoryPath, true);
            return;
        }

        if (!ExtensionAllowed(fileName))
            return;

        string filePath = InternalPath(directoryKey, fileName, subdirectory);

        if (!File.Exists(filePath))
            return;

        File.Delete(filePath);
    }

    private string GetDefaultPath()
    {
        if (string.IsNullOrWhiteSpace(_fileOptions.Root) || string.IsNullOrWhiteSpace(_fileOptions.Source))
            return string.Empty;

        return Path.Combine(_fileOptions.Root, _fileOptions.Source);
    }

    private bool ExtensionAllowed(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return false;

        string extension = Path.GetExtension(fileName);

        return !string.IsNullOrWhiteSpace(extension) && _fileOptions.Extensions.Contains(ToLower(extension));
    }

    private bool ContentTypeAllowed(string contentType) => !string.IsNullOrWhiteSpace(contentType) &&
                                                           _fileOptions.ContentTypes.Contains(ToLower(contentType));

    private string GetContentType(string fileName)
    {
        if (!ExtensionAllowed(fileName))
            return string.Empty;

        string extension = Path.GetExtension(fileName);

        string? contentType = ToLower(extension) switch
        {
            ".txt" => _fileOptions.ContentTypes.Find(x => x.EndsWith("plain")),
            ".html" => _fileOptions.ContentTypes.Find(x => x.EndsWith("html")),
            ".csv" => _fileOptions.ContentTypes.Find(x => x.EndsWith("csv")),
            ".pdf" => _fileOptions.ContentTypes.Find(x => x.EndsWith("pdf")),
            ".zip" => _fileOptions.ContentTypes.Find(x => x.EndsWith("zip")),
            ".xls" => _fileOptions.ContentTypes.Find(x => x.EndsWith("excel")),
            ".xlsx" => _fileOptions.ContentTypes.Find(x => x.EndsWith("sheet")),
            ".png" => _fileOptions.ContentTypes.Find(x => x.EndsWith("png")),
            ".jpg" => _fileOptions.ContentTypes.Find(x => x.EndsWith("jpg")),
            ".jpeg" => _fileOptions.ContentTypes.Find(x => x.EndsWith("jpeg")),
            ".webp" => _fileOptions.ContentTypes.Find(x => x.EndsWith("webp")),
            ".gif" => _fileOptions.ContentTypes.Find(x => x.EndsWith("gif")),
            ".mp4" => _fileOptions.ContentTypes.Find(x => x.EndsWith("mp4")),
            ".mpeg" => _fileOptions.ContentTypes.Find(x => x.EndsWith("mpeg")),
            ".mov" => _fileOptions.ContentTypes.Find(x => x.EndsWith("quicktime")),
            _ => string.Empty
        };

        return contentType ?? string.Empty;
    }

    private static string ToLower(string value) => string.IsNullOrWhiteSpace(value)
        ? string.Empty
        : value.ToLowerInvariant();
}
