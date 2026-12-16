using Circle;

namespace CircleWinForms
{
    public partial class Form1 : Form
    {
        CircleClass circle = new(0);
        RectangleClass rectangle = new(0, 0);

        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Double.TryParse(textBox1.Text, out double radius);
            circle.Radius = radius;
            listBox1.Items.Clear();
            listBox1.Items.Add($"radius: {circle.Radius}");
            listBox1.Items.Add($"circumference: {circle.Circumference}");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            Double.TryParse(textBox2.Text, out double length);
            rectangle.Length = length;
            listBox2.Items.Clear();
            listBox2.Items.Add($"area: {rectangle.Area}");
            listBox2.Items.Add($"circumference: {rectangle.Circumference}");
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            Double.TryParse(textBox3.Text, out double width);
            rectangle.Width = width;
            listBox2.Items.Clear();
            listBox2.Items.Add($"area: {rectangle.Area}");
            listBox2.Items.Add($"circumference: {rectangle.Circumference}");

        }
    }
}
