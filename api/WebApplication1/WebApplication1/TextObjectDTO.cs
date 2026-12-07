namespace WebApplication1;

public class TextObjectDTO {
        public int Index { get; }
        public string Text { get; }
        public string BackColor { get; }
        public string ForeColor { get; }

        public TextObjectDTO(TextObject textObject) {
            Index = textObject.Index;
            Text = textObject.Text;
            BackColor = textObject.BackColor;
            ForeColor = textObject.ForeColor;
        }
}