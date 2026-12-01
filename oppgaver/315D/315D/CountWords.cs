namespace _315D;

public class CountWords {
    private string Output { get; }
    private int Count;
    private string longestWord = "";
    private string _lastWord = "";
    private char _lastCharacter = (char)32;
    public CountWords(string input) {
        CountCharacters(input);
       
        Output = input;
    }

    public string GetInfo() { 
        string OutputText = $"""
                             
                             '{Output}' 
                             contains {Count} words
                             
                             Longest word: {longestWord}({longestWord.Length})
                             
                             """;
        return OutputText;
    }

    private void CountCharacters(string input) {
        foreach (var character in input) {
            if (character == (char)32 && _lastCharacter != (char)32) {
                Count++;
                if (_lastWord != "" && _lastWord.Length > longestWord.Length) {
                    longestWord = _lastWord;
                }
                _lastWord = "";
            }

            if (character != (char)32) {
                _lastWord += $"{character}";
            }
            _lastCharacter = character;
        }
        if (input.Last() != (char)32) {
            Count++;
        }
    }
}