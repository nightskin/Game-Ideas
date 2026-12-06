using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Game : MonoBehaviour
{
    public static Input input;
    public static GameSettings settings;
    public static NoiseGPU noise;
    public static World world;
    
    public Image reticle;
    public PauseMenu pauseMenu;
    public GameObject player;

    
    void Awake()
    {
        world = GameObject.Find("World").GetComponent<World>();
        noise = GetComponent<NoiseGPU>();
        settings = new GameSettings();
        input = new Input();
        input.Enable();
    }

    void OnEnable()
    {
        input.Player.Pause.performed += Pause_performed;
    }

    void OnDisable()
    {
        input.Player.Pause.performed -= Pause_performed;
    }

    private void Pause_performed(InputAction.CallbackContext obj)
    {
        if (pauseMenu.gameObject.activeSelf)
        {
            pauseMenu.Close();
        }
        else
        {
            pauseMenu.Open();
        }
    }
    
    public void QuitToMenu()
    {

    }

    public void QuitToDesktop()
    {
        Application.Quit();
    }


}
