using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Xml.Linq;

namespace WpfApp3
{
    public partial class ComponentSelectionPage : Page
    {
        private List<basepart_> _selectedParts;
        private int _currentPartTypeId;
        public ComponentSelectionPage()
        {
            InitializeComponent();
            _selectedParts = new List<basepart_>();
            _currentPartTypeId = 1;
            LoadPartTypes();
            LoadParts();
            UpdateSelectedList();
        }

        private void LoadPartTypes()
        {
            var partTypes = Core.Context.parttype_.ToList();
            CbPartType.ItemsSource = partTypes;
            CbPartType.SelectedIndex = 0;
            CbPartType.SelectionChanged += CbPartType_SelectionChanged;
        }

        private void LoadParts()
        {
            if (CbPartType.SelectedValue == null) return;

            _currentPartTypeId = (int)CbPartType.SelectedValue;

            var query = Core.Context.basepart_
                .Where(p => p.parttypeid == _currentPartTypeId)
                .ToList();

            if (!string.IsNullOrEmpty(TbSearch.Text) && TbSearch.Text != "Введите название...")
            {
                string search = TbSearch.Text.ToLower();
                query = query.Where(p => p.name.ToLower().Contains(search)).ToList();
            }

            if (CbManufacturer.SelectedValue != null)
            {
                int manId = (int)CbManufacturer.SelectedValue;
                query = query.Where(p => p.manufacturerid == manId).ToList();
            }

            LbParts.ItemsSource = query;
            TxtPartsCount.Text = string.Format("Найдено: {0}", query.Count);

            LoadManufacturers();
        }

        private void LoadManufacturers()
        {
            var manufacturers = Core.Context.manufacturer_
                .Where(m => m.basepart_.Any(p => p.parttypeid == _currentPartTypeId))
                .ToList();

            CbManufacturer.ItemsSource = manufacturers;
            CbManufacturer.DisplayMemberPath = "name";
            CbManufacturer.SelectedValuePath = "id";
            CbManufacturer.SelectedIndex = -1;
            CbManufacturer.SelectionChanged += CbManufacturer_SelectionChanged;
        }

        private void CbPartType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadParts();
        }

        private void CbManufacturer_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadParts();
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadParts();
        }

        private void TbSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            if (TbSearch.Text == "Введите название...")
            {
                TbSearch.Text = "";
                TbSearch.Foreground = Brushes.Black;
            }
        }

        private void TbSearch_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TbSearch.Text))
            {
                TbSearch.Text = "Введите название...";
                TbSearch.Foreground = Brushes.Gray;
            }
        }

        private void BtnAddPart_Click(object sender, RoutedEventArgs e)
        {
            if (LbParts.SelectedItem is basepart_)
            {
                basepart_ selectedPart = (basepart_)LbParts.SelectedItem;
                _selectedParts.RemoveAll(p => p.parttypeid == selectedPart.parttypeid);
                _selectedParts.Add(selectedPart);
                UpdateSelectedList();
                CheckCompatibility();
            }
        }

        private void BtnRemovePart_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && btn.Tag is basepart_)
            {
                basepart_ part = (basepart_)btn.Tag;
                _selectedParts.Remove(part);
                UpdateSelectedList();
                CheckCompatibility();
            }
        }

        private void UpdateSelectedList()
        {
            var displayList = new List<object>();
            foreach (var p in _selectedParts)
            {
                displayList.Add(new
                {
                    name = p.name,
                    price = p.price,
                    TypeName = p.parttype_.name,
                    Part = p
                });
            }

            LbSelectedParts.ItemsSource = displayList;

            decimal total = 0;
            foreach (var p in _selectedParts)
            {
                total += p.price;
            }
            TxtTotalPrice.Text = string.Format("{0:C0}", total);
        }

        private void CheckCompatibility()
        {
            var result = CompatibilityHelper.CheckAssembly(_selectedParts);

            if (result.IsCompatible)
            {
                BorderCompatibility.Background = new SolidColorBrush(Color.FromRgb(232, 245, 233));
                TbCompatibilityStatus.Text = "✅ Все компоненты совместимы!";
                TbCompatibilityStatus.Foreground = Brushes.DarkGreen;
            }
            else
            {
                BorderCompatibility.Background = new SolidColorBrush(Color.FromRgb(255, 243, 224));
                string errorsText = "⚠️ Проблемы совместимости:";
                foreach (var err in result.Errors)
                {
                    errorsText += "\n" + err;
                }
                TbCompatibilityStatus.Text = errorsText;
                TbCompatibilityStatus.Foreground = Brushes.DarkOrange;
            }
        }

        private void BtnSaveAssembly_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedParts.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один компонент!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(TbAssemblyName.Text) || TbAssemblyName.Text == "Название сборки")
            {
                MessageBox.Show("Введите название сборки!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = CompatibilityHelper.CheckAssembly(_selectedParts);
            if (!result.IsCompatible)
            {
                MessageBoxResult confirm = MessageBox.Show(
                    "Обнаружены проблемы с совместимостью!\nВсе равно сохранить?",
                    "Предупреждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (confirm == MessageBoxResult.No) return;
            }

            try
            {
                assembly_ assembly = new assembly_();
                assembly.name = TbAssemblyName.Text;
                assembly.author = string.IsNullOrEmpty(TbAuthorName.Text) || TbAuthorName.Text == "Ваше имя"
                    ? "Аноним"
                    : TbAuthorName.Text;

                Core.Context.assembly_.Add(assembly);
                Core.Context.SaveChanges();

                foreach (var part in _selectedParts)
                {
                    partassembly_ partAssembly = new partassembly_();
                    partAssembly.assemblyid = assembly.id;
                    partAssembly.partid = part.id;
                    Core.Context.partassembly_.Add(partAssembly);
                }

                Core.Context.SaveChanges();

                MessageBox.Show(string.Format("Сборка '{0}' успешно сохранена!", assembly.name), "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                _selectedParts.Clear();
                UpdateSelectedList();
                CheckCompatibility();
                TbAssemblyName.Text = "Название сборки";
                TbAuthorName.Text = "Ваше имя";
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("Ошибка при сохранении: {0}", ex.Message), "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void LoadPartsFromAssembly(List<basepart_> parts, string assemblyName, string author)
        {
            _selectedParts = new List<basepart_>(parts);
            UpdateSelectedList();
            CheckCompatibility();

            TbAssemblyName.Text = assemblyName;
            TbAuthorName.Text = author;
        }
    }
}