namespace _315D;

public class CountWords {
    public string Output;
    public int Count;
    private char _lastCharacter = (char)32;
    public CountWords(string input) {
        foreach (var character in input) {
            if (character == (char)32 && _lastCharacter != (char)32) {
                Count++;
            }
            _lastCharacter = character;
        }
        if (input.Last() != (char)32) {
            Count++;
        }
        Output = input;
    }
}