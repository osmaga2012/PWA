using CRM.Dtos;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using PWA.Interfaces;

namespace PWA.Pages;

public partial class SelectorEmpresaDialog : ComponentBase
{
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = default!;
    [Inject] private IApiClient<EmpresasDto> ServicioEmpresas { get; set; } = default!;

    private List<EmpresasDto> _empresas = new();
    private string _filtro = string.Empty;

    private IEnumerable<EmpresasDto> _empresasFiltradas =>
        string.IsNullOrWhiteSpace(_filtro)
            ? _empresas
            : _empresas.Where(e =>
                (e.CodigoEmpresa?.Contains(_filtro, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (e.NombreB?.Contains(_filtro, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (e.NombreArmador?.Contains(_filtro, StringComparison.OrdinalIgnoreCase) ?? false));

    protected override async Task OnInitializedAsync()
    {
        var resultado = await ServicioEmpresas.GetAllAsync("api/Empresa");
        _empresas = resultado?.OrderBy(e => e.NombreB).ToList() ?? new List<EmpresasDto>();
    }

    private void Seleccionar(EmpresasDto empresa)
    {
        MudDialog.Close(DialogResult.Ok(empresa));
    }

    private void Cancelar() => MudDialog.Cancel();
}
