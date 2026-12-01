namespace _315D;

public class CountWords {
    private string Output { get; }
    private int _count;
    private string _longestWord = "";
    private string _lastWord = "";
    private char _lastCharacter = (char)32;
    public List<string> Words { get; } = new List<string>();
    public CountWords(string input) {
        CountCharacters(input);
        Output = input;
    }

    public string GetInfo() { 
        var outputText = $"""
                             
                             '{Output}' 
                             contains {_count} words
                             
                             Longest word: {_longestWord}({_longestWord.Length})
                             
                             """;
        return outputText;
    }

    private void CountCharacters(string input) {
        foreach (var character in input) {
            if (character == (char)32 && _lastCharacter != (char)32) {
                _count++;
                if (_lastWord != "" && _lastWord.Length > _longestWord.Length) {
                    _longestWord = _lastWord;
                }
                Words.Add(_lastWord);
                _lastWord = "";
            }

            if (character != (char)32) {
                _lastWord += $"{character}";
            }
            _lastCharacter = character;
        }
        if (input.Last() != (char)32) {
            _count++;
            Words.Add(_lastWord);
        }
    }
    public string PrintWords() {
        string allWords = "";
        foreach (var word in Words) {
            allWords += $"{word}";
        }

        return allWords;
    }
}