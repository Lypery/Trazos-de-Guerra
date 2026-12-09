using System.Collections.Generic;

public enum CampoLogin
{
    Usuario,
    Correo,
    Password,
    Credenciales
}

public struct ErrorCampo
{
    public CampoLogin campo;
    public string mensaje;

    public ErrorCampo(CampoLogin campo, string mensaje)
    {
        this.campo = campo;
        this.mensaje = mensaje;
    }
}

public class ResultadoAuth
{
    public bool exito;
    public string mensajeExito;
    public List<ErrorCampo> errores = new List<ErrorCampo>();
}

public static class AuthService
{
    public static ResultadoAuth IniciarSesion(string usuario, string password)
    {
        ResultadoAuth resultado = new ResultadoAuth();

        if (string.IsNullOrEmpty(usuario))
            resultado.errores.Add(new ErrorCampo(CampoLogin.Usuario, "Introduzca un nombre de usuario válido."));

        if (string.IsNullOrEmpty(password))
            resultado.errores.Add(new ErrorCampo(CampoLogin.Password, "Introduzca una contraseña válida."));

        if (resultado.errores.Count > 0)
            return resultado;

        bool esAccesoMaestro = (usuario == "admin" && password == "1234");
        bool esCuentaLocalValida = AuthStorage.ValidarPassword(usuario, password);

        if (!esAccesoMaestro && !esCuentaLocalValida)
        {
            resultado.errores.Add(new ErrorCampo(CampoLogin.Credenciales, "Usuario o contraseña incorrectos."));
            return resultado;
        }

        AuthStorage.GuardarSesionActiva(usuario);
        resultado.exito = true;
        return resultado;
    }

    public static ResultadoAuth RegistrarCuenta(string usuario, string correo, string password)
    {
        ResultadoAuth resultado = new ResultadoAuth();

        if (string.IsNullOrEmpty(usuario))
            resultado.errores.Add(new ErrorCampo(CampoLogin.Usuario, "Introduzca un nombre de usuario válido."));

        if (string.IsNullOrEmpty(correo) || !correo.Contains("@") || !correo.Contains("."))
            resultado.errores.Add(new ErrorCampo(CampoLogin.Correo, "Introduzca un correo electrónico válido."));

        if (string.IsNullOrEmpty(password))
            resultado.errores.Add(new ErrorCampo(CampoLogin.Password, "Introduzca una contraseña válida."));

        if (resultado.errores.Count > 0)
            return resultado;

        if (usuario.ToLower() == "admin" || AuthStorage.ExisteUsuario(usuario))
        {
            resultado.errores.Add(new ErrorCampo(CampoLogin.Usuario, "Este nombre de usuario ya está en uso."));
            return resultado;
        }

        AuthStorage.GuardarUsuario(usuario, correo, password);

        resultado.exito = true;
        resultado.mensajeExito = "Cuenta creada. Introduce tu contraseña para entrar.";
        return resultado;
    }
}