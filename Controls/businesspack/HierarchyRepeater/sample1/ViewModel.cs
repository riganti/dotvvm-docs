using System.Collections.Generic;
using DotVVM.Framework.ViewModel;

namespace DotvvmWeb.Views.Docs.Controls.businesspack.HierarchyRepeater.sample1
{
    public class ViewModel : DotvvmViewModelBase
    {
        public List<Folder> Folders { get; set; } = CreateFolders();

        public void Clear() => Folders.Clear();
        public void Restore() => Folders = CreateFolders();

        private static List<Folder> CreateFolders() => new List<Folder>
        {
            new Folder { Name = "Projects", Children = { new Folder { Name = "Website" } } },
            new Folder { Name = "Archive" }
        };
    }

    public class Folder
    {
        public string Name { get; set; }
        public List<Folder> Children { get; set; } = new List<Folder>();
    }
}
