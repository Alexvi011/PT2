// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Domain.Shared.Views;

public class ViGrid<TData> where TData : class
{
    public int Total { get; set; }

    public List<TData> Records { get; set; } = [];

    public ViGrid() { }

    public ViGrid(IEnumerable<TData> records, int total)
    {
        Records = records.ToList();
        Total = total;
    }
}
