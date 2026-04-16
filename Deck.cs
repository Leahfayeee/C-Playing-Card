using System;

public class Deck
{
    // Private constants
    private const int NUMBER_OF_CARDS = 52;
    private readonly string[] CARD_RANKS = { "2", "3", "4", "5", "6", "7", "8", "9", "10",
                                             "Jack", "Queen", "King", "Ace" };
    private readonly string[] CARD_COLORS = { "Red", "Black" };
    private readonly string[] CARD_SUITS = { "Hearts", "Diamonds", "Spades", "Clubs" };
    private readonly int[] CARD_VALUES = { 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14 };

    // Private member variables
    List<string> _deckOfCards = new List<string> {"2", "3", "4", "5", "6", "7", "8", "9", "10",
                                             "Jack", "Queen", "King", "Ace"};      // Array to hold Card objects
    int m_currentCardIndex;     // Used to keep track of which card is next to be dealt

    // Property returns number of cards remaining in deck
    public int NumCardsInDeck
    {
        get
        {
            return m_currentCardIndex + 1;
        } // end get
    } // end property

    // Constructor
    public Deck(bool buildDeck = true)
    {
        // Initialize an array of 52 null Card objects
        m_deckOfCards = new Card[NUMBER_OF_CARDS];

        // If this is a new deck to be built
        if (buildDeck)
        {
            this.BuildDeck();   // Create all 52 playing cards
            this.Shuffle();
        } // end if
    } // end constructor

    // Creates all card objects and adds them to m_cards array
    private void BuildDeck()
    {
        m_currentCardIndex = NUMBER_OF_CARDS - 1;  // Set deal index to top card in deck

        // Create and add all cards to the m_cards array
        for (int i = 0; i < NUMBER_OF_CARDS; i++)
        {
            m_deckOfCards[i] = new Card(CARD_RANKS[i % 13], CARD_COLORS[i / 26], CARD_SUITS[i / 13], CARD_VALUES[i % 13]);
        } // end for
    } // end method

    // Shuffles the array of cards
    public void Shuffle(int numberOfShuffles = 5)
    {
        Random rnd = new Random();
        Card tempCard;

        m_currentCardIndex = NUMBER_OF_CARDS - 1;  // Set deal index to top card in deck

        // Shuffle a specified number of times (default is 5)
        for (int i = 0; i < numberOfShuffles; i++)
        {
            // Fisher-Yates shuffling algorithm
            for (int j = m_deckOfCards.Length - 1; j > 0; j--)
            {
                int randomIndex = rnd.Next(0, j + 1);

                tempCard = m_deckOfCards[j];
                m_deckOfCards[j] = m_deckOfCards[randomIndex];
                m_deckOfCards[randomIndex] = tempCard;
            } // end for
        } // end for
    } // end method

    // Returns "top" cards of deck
    public Card DealCard()
    {
        return m_deckOfCards[m_currentCardIndex--];
    } // end method

    // Overridden ToString() method
    public override string ToString() => $"{this.NumCardsInDeck} remaining in the deck";
} // end class