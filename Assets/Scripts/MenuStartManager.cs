using UnityEngine;
using UnityEngine.SceneManagement;
public class MenuStartManager : MonoBehaviour
{
    [SerializeField] private GameObject MenuPanel; 
    [SerializeField] private GameObject RulePanel;
    private void Awake()
    {
        MenuPanel.SetActive(true);
        RulePanel.SetActive(false);
    }
    public void StartGame()
    {
        SceneManager.LoadScene("Game");
    }
    public void ShowRule()
    {
        RulePanel.SetActive(true);
    }
    public void HideRule()
    {
        RulePanel.SetActive(false);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
