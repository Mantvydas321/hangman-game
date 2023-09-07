namespace hangman;

public enum HangmanStatus {
    IN_PROGRESS,
    LOST,
    WON
}

public class Hangman
{
    public static readonly string[] WORDS = new string[213] {
        "abyssinian","albatross","alligator","angelfish","ant","anteater","antelope","armadillo","baboon","badger","bandicoot","bat","beagle","bear","beaver","bee","beetle","bird","bison","boar","bobcat","bombay","bongo","bonobo","booby","buffalo","bulldog","bullfrog","butterfly","camel","capybara","cat","caterpillar","catfish","centipede","chameleon","cheetah","chicken","chihuahua","chimpanzee","chinchilla","chipmunk","civet","cockroach","cougar","cow","coyote","crab","crane","cuttlefish","deer","dingo","dodo","dog","dolphin","donkey","dragon","dragonfly","drever","duck","eagle","earwig","eel","elephant","emu","falcon","ferret","fish","flamingo","flounder","fox","frog","gecko","gerbil","gibbon","giraffe","goat","goose","gopher","gorilla","grasshopper","grey seal","greyhound","grizzly bear","grouse","guinea fowl","guppy","hamster","harrier","hedgehog","heron","hippopotamus","horse","hound","howler monkey","hummingbird","hyena","i","ibis","iguana","jackal","jaguar","jellyfish","kangaroo","king crab","kingfisher","kiwi","koala","lemming","lemur","leopard","lion","lionfish","lizard","llama","lobster","lynx","m","macaque","macaw","mammoth","manatee","mandrill","markhor","marmoset","meerkat","millipede","mole","mongoose","mongrel","monkey","moose","moth","mouse","mule","newt","nightingale","ocelot","octopus","opossum","orangutan","oriole","ostrich","otter","owl","oyster","panther","parrot","peacock","pelican","penguin","pheasant","pig","pike","piranha","platypus","porcupine","possum","prawn","puffin","puma","quail","rabbit","raccoon","rat","rattlesnake","reindeer","rhinoceros","robin","salamander","scorpion","seahorse","seal","shark","sheep","shrimp","skunk","sloth","snail","snake","sparrow","sponge","squid","squirrel","stingray","stoat","swan","tamarin","tapir","tarantula","termite","tiger","toad","tortoise","toucan","turkey","turtle","vole","vulture","wallaby","walrus","warthog","wasp","weasel","whale","wildebeest","wolf","wolfhound","wolverine","wombat","woodpecker","yak","zebra"
    };

    public static readonly string[] STEPS = new string[7] {
    """
      +---+
      |   |
          |
          |
          |
          |
    =========
    """,
    """
      +---+
      |   |
      O   |
          |
          |
          |
    =========
    """,
    """
      +---+
      |   |
      O   |
      |   |
          |
          |
    =========
    """,
    """
      +---+
      |   |
      O   |
     /|   |
          |
          |
    =========
    """,
    """
      +---+
      |   |
      O   |
     /|\  |
          |
          |
    =========
    """,
    """
      +---+
      |   |
      O   |
     /|\  |
     /    |
          |
    =========
    """,
    """
      +---+
      |   |
      O   |
     /|\  |
     / \  |
          |
    =========
    """
    };

    // The word we are currently trying to to guess
    private string word;

    // Current step for the hangman
    // Starts at zero
    // Increases by 1 for each guess
    // The hangman is dead when step reaches 6
    private int step = 0;

    // List of guessed characters
    private List<char> guesses = new List<char>();

    private HangmanStatus Status() {
        if(step >= 7) {
            return HangmanStatus.LOST;
        }
        bool won = true;
        for (int i = 0; i < word.Length; i++)
        {
            char c = word[i];
            if(!guesses.Contains(c))
            {
                won = false;
                break;
            }
        }
        if (won)
        {
            return HangmanStatus.WON;
        }
        return HangmanStatus.IN_PROGRESS;
    }

    private void Reset() {       
        Random random = new Random();
        int pos = random.Next(0, 213);
        word = WORDS[pos];
        
        step = 0;

        guesses.Clear();
    }

    private char MaskChar(char c)
    {
        if (guesses.Contains(c))
        {
            return c;
        }
        else
        {
            return '_';
        }
    }


    private void Draw() {
        Console.Clear();

        Console.WriteLine(STEPS[step]);
        Console.WriteLine();

        Console.WriteLine("The category is 'animal'");

        char[] guessedCharacters = guesses.ToArray();
        string guessed = InterleaveWhitespace(new string(guessedCharacters));
        Console.WriteLine("Previous guesses '{0}'", guessed);

        char[] maskedCharacters = word
            .Select(MaskChar)
            .ToArray();
        string maskedWord = InterleaveWhitespace(new string(maskedCharacters));
        Console.WriteLine("The word is '{0}'", maskedWord);

        Console.WriteLine();
    }

    private void Guess() {

        while (true)
        {
            Console.WriteLine("Please guess a character:");
            string line = Console.ReadLine();

            if (line.Length != 1) {
                Console.WriteLine("You can only guess one character at a time. Please try again.");
                continue;
            }

            char c = line[0];
            if(guesses.Contains(c))
            {
                Console.WriteLine("You have already written that letter. Please try again");
                continue;
            }
            guesses.Add(c);
            if(!word.Contains(c))
            {
                step++;
            }

            return;
        }
    }

    public HangmanStatus PlayRound()
    {
        HangmanStatus status;
        do {
            Draw();
            Guess();
            status = Status();
        } while (status == HangmanStatus.IN_PROGRESS);

        return status;
    }

    static void Main(string[] args)
    {
        Hangman hangman = new Hangman();

        bool playAgain;
        do {
            hangman.Reset();

            HangmanStatus status = hangman.PlayRound();
            if (status == HangmanStatus.WON)
            {
                Console.WriteLine("You have won! Press Enter to play again.,");
            }
            else if (status == HangmanStatus.LOST)
            {
                Console.WriteLine("You have lost! Press Enter to play again.,");
            }

            ConsoleKeyInfo key = Console.ReadKey();
            playAgain = key.Key == ConsoleKey.Enter;
        }
        while (playAgain);
    }

    private static string InterleaveWhitespace(string input)
    {
        bool firstChar = true;
        string output = "";
        foreach (char c in input)
        {
            if (firstChar)
            {
                firstChar = false;
            }
            else
            {
                output += ' ';
            }

            output += c;
        }
        return output;
    }
}