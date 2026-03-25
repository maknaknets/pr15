using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WpfApp3;

namespace WpfApp3
{
    public partial class SavedAssembliesPage : Page
    {
        public SavedAssembliesPage()
        {
            InitializeComponent();
            LoadAssemblies();
        }

        private void LoadAssemblies()
        {
            var assemblies = Core.Context.assembly_
                .Select(a => new
                {
                    id = a.id,
                    name = a.name,
                    author = a.author,
                    TotalPrice = a.partassembly_.Sum(p => p.basepart_.price),
                    PartsCount = a.partassembly_.Count(),
                    PartsInfo = string.Join(", ", a.partassembly_.Take(3).Select(p => p.basepart_.name).ToArray()) +
                               (a.partassembly_.Count() > 3 ? "..." : "")
                })
                .OrderByDescending(a => a.id)
                .ToList();

            LbAssemblies.ItemsSource = assemblies;
        }

        private void LbAssemblies_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            EditSelectedAssembly();
        }

        private void BtnEditAssembly_Click(object sender, RoutedEventArgs e)
        {
            EditSelectedAssembly();
        }

        private void EditSelectedAssembly()
        {
            dynamic selected = LbAssemblies.SelectedItem;
            if (selected != null)
            {
                int assemblyId = selected.id;
                var assembly = Core.Context.assembly_
                    .FirstOrDefault(a => a.id == assemblyId);

                if (assembly != null)
                {
                    var parts = Core.Context.partassembly_
                        .Where(p => p.assemblyid == assembly.id)
                        .Select(p => p.basepart_)
                        .ToList();

                    ComponentSelectionPage selectionPage = new ComponentSelectionPage();
                    selectionPage.LoadPartsFromAssembly(parts, assembly.name, assembly.author);

                    if (NavigationService != null)
                    {
                        NavigationService.Navigate(selectionPage);
                    }
                }
            }
        }

        private void BtnDeleteAssembly_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && btn.Tag is int)
            {
                int assemblyId = (int)btn.Tag;

                MessageBoxResult confirm = MessageBox.Show(
                    "Вы действительно хотите удалить эту сборку?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (confirm == MessageBoxResult.Yes)
                {
                    try
                    {
                        var partAssemblies = Core.Context.partassembly_
                            .Where(p => p.assemblyid == assemblyId)
                            .ToList();

                        foreach (var pa in partAssemblies)
                        {
                            Core.Context.partassembly_.Remove(pa);
                        }

                        var assembly = Core.Context.assembly_.Find(assemblyId);
                        if (assembly != null)
                        {
                            Core.Context.assembly_.Remove(assembly);
                        }

                        Core.Context.SaveChanges();
                        LoadAssemblies();

                        MessageBox.Show("Сборка удалена", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(string.Format("Ошибка: {0}", ex.Message), "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}