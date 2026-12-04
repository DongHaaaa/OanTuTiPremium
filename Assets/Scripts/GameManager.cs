using UnityEngine;

public class GameManager : MonoBehaviour
{
    public PlayerState playerState = new PlayerState();
    public PlayerState enemyState = new PlayerState();
    [SerializeField] private CardList cardList;
    private void Start()
    {
        playerState.deck = cardList.deck;
        enemyState.deck = cardList.deck;
        XaoBai(playerState);
        XaoBai(enemyState);
    }
    public void XaoBai(PlayerState state)
    {
        for(int i = 0; i < state.deck.Count; i++)
        {
            int randomIndex = Random.Range(0, state.deck.Count);
            int temp = state.deck[i];
            state.deck[i] = state.deck[randomIndex];
            state.deck[randomIndex] = temp;
        }
    }
}
