using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class LoginManager : MonoBehaviour
{
    [Header("Gestores y Paneles")]
    public UIManager uiManager;
    public GameObject panelLogin;
    public GameObject grupoCorreo;

    [Header("Estilo de Pestañas")]
    public Image imgTabLogin;
    public TextMeshProUGUI txtTabLogin;
    public Image imgTabRegistro;
    public TextMeshProUGUI txtTabRegistro;

    [Header("Campos del Formulario")]
    public TMP_InputField inputUsuario;
    public TMP_InputField inputCorreo;
    public TMP_InputField inputPassword;
    public TextMeshProUGUI txtBotonEntrar;

    [Header("Textos de Error por Campo")]
    public TextMeshProUGUI txtErrUsuario;
    public TextMeshProUGUI txtErrCorreo;
    public TextMeshProUGUI txtErrPassword;

    [Header("Visibilidad de Contraseña")]
    public Image imgIconoOjo;
    public Sprite spriteAccionVer;
    public Sprite spriteAccionOcultar;

    private Image imgInputUsuario;
    private Image imgInputCorreo;
    private Image imgInputPassword;

    private bool esModoRegistro = false;
    private bool passwordVisible = false;

    private readonly Color32 colorTabActiva = new Color32(207, 169, 104, 255);
    private readonly Color32 colorTabInactiva = new Color32(20, 33, 38, 0);
    private readonly Color32 colorTextoActivo = new Color32(10, 19, 23, 255);
    private readonly Color32 colorTextoInactivo = new Color32(138, 155, 163, 255);
    private readonly Color32 colorInputNormal = new Color32(28, 43, 50, 255);
    private readonly Color32 colorInputError = new Color32(95, 34, 38, 255);
    private readonly Color32 colorTextoError = new Color32(235, 95, 95, 255);

    private void Start()
    {
        if (inputUsuario != null)
        {
            imgInputUsuario = inputUsuario.GetComponent<Image>();
            inputUsuario.onValueChanged.AddListener(_ => LimpiarErrorCampo(imgInputUsuario, txtErrUsuario));
        }

        if (inputCorreo != null)
        {
            imgInputCorreo = inputCorreo.GetComponent<Image>();
            inputCorreo.onValueChanged.AddListener(_ => LimpiarErrorCampo(imgInputCorreo, txtErrCorreo));
        }

        if (inputPassword != null)
        {
            imgInputPassword = inputPassword.GetComponent<Image>();
            inputPassword.onValueChanged.AddListener(_ => LimpiarErrorCampo(imgInputPassword, txtErrPassword));
        }

        ActivarModoLogin();
    }

    private void Update()
    {
        if (Keyboard.current != null &&
            (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame))
        {
            ProcesarFormulario();
        }
    }

    public void ActivarModoLogin()
    {
        esModoRegistro = false;
        if (grupoCorreo != null) grupoCorreo.SetActive(false);
        if (txtBotonEntrar != null) txtBotonEntrar.text = "Entrar al campo";

        ActualizarEstiloTabs(true);
        LimpiarTodosLosErrores();
        ResetearVisibilidadPassword();
    }

    public void ActivarModoRegistro()
    {
        esModoRegistro = true;
        if (grupoCorreo != null) grupoCorreo.SetActive(true);
        if (txtBotonEntrar != null) txtBotonEntrar.text = "Crear cuenta";

        ActualizarEstiloTabs(false);
        LimpiarTodosLosErrores();
        ResetearVisibilidadPassword();
    }

    public void ProcesarFormulario()
    {
        LimpiarTodosLosErrores();

        string usuario = inputUsuario != null ? inputUsuario.text.Trim() : "";
        string correo = inputCorreo != null ? inputCorreo.text.Trim() : "";
        string password = inputPassword != null ? inputPassword.text : "";

        ResultadoAuth resultado = esModoRegistro
            ? AuthService.RegistrarCuenta(usuario, correo, password)
            : AuthService.IniciarSesion(usuario, password);

        if (!resultado.exito)
        {
            AplicarErroresVisuales(resultado);
            return;
        }

        if (esModoRegistro)
        {
            if (inputPassword != null) inputPassword.text = "";
            ActivarModoLogin();
            MostrarAvisoExito(resultado.mensajeExito);
        }
        else
        {
            CerrarVentana();
        }
    }

    public void AlternarVisibilidadPassword()
    {
        if (inputPassword == null) return;

        passwordVisible = !passwordVisible;
        inputPassword.contentType = passwordVisible
            ? TMP_InputField.ContentType.Standard
            : TMP_InputField.ContentType.Password;
        inputPassword.ForceLabelUpdate();

        if (imgIconoOjo != null)
        {
            Sprite objetivo = passwordVisible ? spriteAccionOcultar : spriteAccionVer;
            if (objetivo != null) imgIconoOjo.sprite = objetivo;
        }
    }

    public void CerrarVentana()
    {
        if (panelLogin != null) panelLogin.SetActive(false);
    }

    private void ActualizarEstiloTabs(bool loginActivo)
    {
        if (imgTabLogin != null) imgTabLogin.color = loginActivo ? colorTabActiva : colorTabInactiva;
        if (txtTabLogin != null) txtTabLogin.color = loginActivo ? colorTextoActivo : colorTextoInactivo;
        if (imgTabRegistro != null) imgTabRegistro.color = loginActivo ? colorTabInactiva : colorTabActiva;
        if (txtTabRegistro != null) txtTabRegistro.color = loginActivo ? colorTextoInactivo : colorTextoActivo;
    }

    private void ResetearVisibilidadPassword()
    {
        passwordVisible = false;
        if (inputPassword != null)
        {
            inputPassword.contentType = TMP_InputField.ContentType.Password;
            inputPassword.ForceLabelUpdate();
        }
        if (imgIconoOjo != null && spriteAccionVer != null) imgIconoOjo.sprite = spriteAccionVer;
    }

    private void AplicarErroresVisuales(ResultadoAuth resultado)
    {
        foreach (ErrorCampo error in resultado.errores)
        {
            switch (error.campo)
            {
                case CampoLogin.Usuario:
                    MarcarErrorCampo(imgInputUsuario, txtErrUsuario, error.mensaje);
                    break;
                case CampoLogin.Correo:
                    MarcarErrorCampo(imgInputCorreo, txtErrCorreo, error.mensaje);
                    break;
                case CampoLogin.Password:
                    MarcarErrorCampo(imgInputPassword, txtErrPassword, error.mensaje);
                    break;
                case CampoLogin.Credenciales:
                    if (imgInputUsuario != null) imgInputUsuario.color = colorInputError;
                    MarcarErrorCampo(imgInputPassword, txtErrPassword, error.mensaje);
                    break;
            }
        }
    }

    private void MostrarAvisoExito(string mensaje)
    {
        if (txtErrUsuario == null) return;
        txtErrUsuario.color = colorTabActiva;
        txtErrUsuario.text = mensaje;
        txtErrUsuario.gameObject.SetActive(true);
    }

    private void MarcarErrorCampo(Image imgCampo, TextMeshProUGUI txtError, string mensaje)
    {
        if (imgCampo != null) imgCampo.color = colorInputError;
        if (txtError != null)
        {
            txtError.color = colorTextoError;
            txtError.text = mensaje;
            txtError.gameObject.SetActive(true);
        }
    }

    private void LimpiarErrorCampo(Image imgCampo, TextMeshProUGUI txtError)
    {
        if (imgCampo != null) imgCampo.color = colorInputNormal;
        if (txtError != null) txtError.gameObject.SetActive(false);
    }

    private void LimpiarTodosLosErrores()
    {
        LimpiarErrorCampo(imgInputUsuario, txtErrUsuario);
        LimpiarErrorCampo(imgInputCorreo, txtErrCorreo);
        LimpiarErrorCampo(imgInputPassword, txtErrPassword);
    }
}