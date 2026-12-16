using GsmAccoynting.Entities;
using GsmAccoynting.Entities.Enums;
using System;
using System.Linq;
using System.Windows.Forms;

namespace GsmAccoynting.Forms.Routes
{
    public partial class RouteEditForm : Form
    {
        private readonly Route? _original;

        public Route Result { get; private set; } = null!;

        public RouteEditForm() : this(null) { }

        public RouteEditForm(Route? original)
        {
            _original = original;
            InitializeComponent();

            foreach (var value in Enum.GetValues(typeof(RouteType)).Cast<RouteType>())
            {
                if (value != RouteType.None)
                    clbRouteType.Items.Add(value);
            }

            if (original is not null)
            {
                Text = "Редактирование маршрута";
                txtName.Text = original.Name;
                numDistance.Value = (decimal)original.DistanceKm;

                for (int i = 0; i < clbRouteType.Items.Count; i++)
                {
                    if (original.RouteType.HasFlag((RouteType)clbRouteType.Items[i]!))
                        clbRouteType.SetItemChecked(i, true);
                }
            }
            else
            {
                Text = "Добавление маршрута";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                RouteType type = RouteType.None;
                foreach (var item in clbRouteType.CheckedItems)
                    type |= (RouteType)item;

                Result = Route.Create(_original?.Id ?? 0, txtName.Text, (double)numDistance.Value, type);
                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e) => DialogResult = DialogResult.Cancel;
    }
}
