using UnityEngine;

public class PanelManager : MonoBehaviour
{
    [SerializeField] private GameObject BoardPanel;
    [SerializeField] private GameObject HandPanel;
    [SerializeField] private GameObject ActionPanel;
    [SerializeField] private GameObject ChoicePanel;
    [SerializeField] private GameObject TrapPanel;
    [SerializeField] private GameObject ReactionPanel;
    [SerializeField] private GameObject InfoPanel;
    [SerializeField] private GameObject ResultPanel;
    private void Start()
    {
        BoardPanel.SetActive(true);
        HandPanel.SetActive(false);
        ActionPanel.SetActive(false);
        ChoicePanel.SetActive(false);
        TrapPanel.SetActive(false);
        ReactionPanel.SetActive(false);
        InfoPanel.SetActive(false);
        ResultPanel.SetActive(false);
    }
}
