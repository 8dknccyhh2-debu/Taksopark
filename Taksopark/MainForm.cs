using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Taksopark
{
    public partial class MainForm : Form
    {
        List<Car> cars = new List<Car>();

        public MainForm()
        {
            InitializeComponent();

            //cars.Add(new Car("А111АА"));
            //cars.Add(new Car("В222ВВ"));
            //cars.Add(new Car("С333СС"));
            //cars.Add(new Car("Е444ЕЕ"));

            //listBoxCars.DataSource = cars;
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            if (listBoxCars.SelectedItem == null)
                return;

            Car car = (Car)listBoxCars.SelectedItem;
        }

        private void listBoxCars_SelectedIndexChanged(object sender, EventArgs e)
        {
            cars.Add(new Car("А111АА"));
            cars.Add(new Car("В222ВВ"));
            cars.Add(new Car("С333СС"));
            cars.Add(new Car("Е444ЕЕ"));

            listBoxCars.DataSource = cars;
        }
    }
}
