namespace ApiObligatorio.Security;

public static class RolesSiga
{
    public const string AdministradorGeneral = "AdministradorGeneral";
    public const string AdministradorEmpresa = "AdministradorEmpresa";
    public const string IngenieroAgronomo = "IngenieroAgronomo";
    public const string Operario = "Operario";
    public const string AdministrarUsuarios = "AdministrarUsuariosEmpresa";
    public const string RestablecerContrasena = "RestablecerContrasena";
    public const string GeneralVigente = "AdministradorGeneralVigente";
    public static bool EsEmpresarial(string nombre) => nombre is AdministradorEmpresa or IngenieroAgronomo or Operario;
}

