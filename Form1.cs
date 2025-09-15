using System.Diagnostics;
using System.Windows.Forms;

namespace Assignment3._4._1
{
    public partial class Form1 : Form
    {
        List<Coffee> coffeeList = new List<Coffee>();
        public Form1()
        {
            InitializeComponent();

            // Initialize the student list and bind it to the DataGridView
            coffeeList = GetCoffeeList();
            dataGridView1.DataSource = coffeeList;

            // Set up ComboBoxes for Grade and MonthOfAdmission enums
            sizeComboBox.DataSource = Enum.GetValues(typeof(Coffee.ServingSize));
            grindComboBox.DataSource = Enum.GetValues(typeof(Coffee.CoffeeGrind));
        }

        public static List<Coffee> GetCoffeeList()
        {
            List<Coffee> coffList = new List<Coffee>();
            coffList.Add(new Coffee("Cappuccino", 3.00m, 200, Coffee.ServingSize.Medium, Coffee.CoffeeGrind.Fine));

            coffList.Add(new Coffee("Latte", 2.50m, 300, Coffee.ServingSize.Large, Coffee.CoffeeGrind.Medium_Coarse));

            return coffList;
        }

        public class Beverage
        {
            public string Name { get; set; }
            public decimal Price { get; set; }
            public int Calories { get; set; }
            public ServingSize BeverageSize { get; set; }
            public enum ServingSize
            {
                Small,
                Medium,
                Large,
                Extra_Large
            }

            public Beverage(string name, decimal price, int calories, ServingSize drinkSize)
            {
                Name = name;
                Price = price;
                Calories = calories;
                BeverageSize = drinkSize;
            }
        }

        public class Coffee : Beverage
        {
            public CoffeeGrind GrindType { get; set; }

            public enum CoffeeGrind
            {
                Coarse,
                Medium_Coarse,
                Medium,
                Fine,
                Extra_Fine
            }

            public Coffee(string name, decimal price, int calories, ServingSize drinkSize, CoffeeGrind grindType)
                : base(name, price, calories, drinkSize)
            {
                GrindType = grindType;
            }
        }

        private void addCoffeeButton_Click(object sender, EventArgs e)
        {
            // Input validation
            if (string.IsNullOrWhiteSpace(coffeeNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(coffeePriceTextBox.Text) ||
                string.IsNullOrWhiteSpace(coffeeCalorieTextBox.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            // Check if Calories is a valid number
            else if (!int.TryParse(coffeeCalorieTextBox.Text, out _))
            {
                MessageBox.Show("Coffee calories must be a valid number.");
                return;
            }
            // Check if Price is a valid decimal number
            else if (!decimal.TryParse(coffeePriceTextBox.Text, out _))
            {
                MessageBox.Show("Coffee price must be a valid decimal number.");
                return;
            }
            // Add new coffee item to the list
            string name = coffeeNameTextBox.Text;
            decimal price = Convert.ToDecimal(coffeePriceTextBox.Text);
            int calories = Convert.ToInt32(coffeeCalorieTextBox.Text);
            Coffee.ServingSize selectedSize = (Coffee.ServingSize)sizeComboBox.SelectedItem;
            Coffee.CoffeeGrind selectedGrind = (Coffee.CoffeeGrind)grindComboBox.SelectedItem;
            coffeeList.Add(new Coffee(name, price, calories, selectedSize, selectedGrind));
            resultLabel.Text = "Coffee entry added successfully!";
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = coffeeList;
        
        }

        private void deleteCoffeeButton_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Get the selected item from the underlying List
                // Assuming your DataGridView is bound to a List<Student>
                var selectedItem = (Coffee)dataGridView1.SelectedRows[0].DataBoundItem;

                // Remove the item from the List
                // Assuming your BindingList is named 'studentList'
                coffeeList.Remove(selectedItem);

                resultLabel.Text = "Coffee entry deleted successfully!";
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = coffeeList;
            }
            else
            {
                // Display error message to select a row
                MessageBox.Show("Please select a row to delete.");
                return;
            }
        }
    }
}
