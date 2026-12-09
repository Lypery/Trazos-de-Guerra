using UnityEngine;

public static class AuthStorage
{
    private const string PrefPassPrefix = "TDG_Pass_";
    private const string PrefEmailPrefix = "TDG_Email_";
    private const string PrefUsuarioActual = "TDG_UsuarioActual";

    public static bool ExisteUsuario(string usuario)
    {
        return PlayerPrefs.HasKey(PrefPassPrefix + usuario);
    }

    public static bool ValidarPassword(string usuario, string password)
    {
        return ExisteUsuario(usuario) && PlayerPrefs.GetString(PrefPassPrefix + usuario) == password;
    }

    public static void GuardarUsuario(string usuario, string correo, string password)
    {
        PlayerPrefs.SetString(PrefPassPrefix + usuario, password);
        PlayerPrefs.SetString(PrefEmailPrefix + usuario, correo);
        PlayerPrefs.Save();
    }

    public static void GuardarSesionActiva(string usuario)
    {
        PlayerPrefs.SetString(PrefUsuarioActual, usuario);
        PlayerPrefs.Save();
    }
}