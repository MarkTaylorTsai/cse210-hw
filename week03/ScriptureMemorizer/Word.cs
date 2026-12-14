namespace Cse210.Week03.ScriptureMemorizer;

public class Word
{
    private readonly string _text;
    private bool _isHidden;

    public Word(string text)
    {
        _text = text;
        _isHidden = false;
    }

    public void Hide()
    {
        _isHidden = true;
    }

    public void Show()
    {
        _isHidden = false;
    }

    public bool IsHidden()
    {
        return _isHidden;
    }

    /// <summary>
    /// Returns the word, or underscores in place of its letters when hidden.
    /// Punctuation stays visible so the reader keeps the sentence shape.
    /// </summary>
    public string GetDisplayText()
    {
        if (!_isHidden)
        {
            return _text;
        }

        return new string(_text.Select(c => char.IsLetterOrDigit(c) ? '_' : c).ToArray());
    }
}
