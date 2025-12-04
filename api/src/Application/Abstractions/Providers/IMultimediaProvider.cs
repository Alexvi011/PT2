// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Microsoft.AspNetCore.Http;

namespace Application.Abstractions.Providers;

public interface IMultimediaProvider
{
    string DirectoryPath(DirectoryKey directoryKey, string subdirectory = "");

    string ExternalPath(DirectoryKey directoryKey, string fileName, string subdirectory = "");

    List<string> ExternalPaths(DirectoryKey directoryKey, string fileNamesJson);

    string InternalPath(DirectoryKey directoryKey, string fileName, string subdirectory = "");

    List<string> InternalPaths(DirectoryKey directoryKey, string fileNamesJson);

    bool IsImageFile(string fileName);

    UploadFileKey Upload(IFormFile? file, DirectoryKey directoryKey, ref string fileName);

    void Delete(DirectoryKey directoryKey, string fileName, string subdirectory = "");
}
