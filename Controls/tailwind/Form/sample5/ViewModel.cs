using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotVVM.Controls.Tailwind.Controls;
using DotVVM.Framework.Controls;
using DotVVM.Framework.ViewModel;

namespace DotvvmWeb.Views.Docs.Controls.tailwind.Form.sample5
{
    public class ViewModel : DotvvmViewModelBase
    {
        public string TeamName { get; set; } = "Documentation";

        public string Note { get; set; }

        public string Result { get; set; }

        public FilteredGridViewDataSet<Member> Members { get; set; } = new();

        public override Task PreRender()
        {
            if (Members.IsRefreshRequired)
            {
                Members.LoadFromQueryable(GetMembers());
            }
            return base.PreRender();
        }

        public void Save()
        {
            Result = $"Team {TeamName} was saved.";
        }

        private static IQueryable<Member> GetMembers() => new List<Member>
        {
            new() { Name = "Alice Brown", Role = "Developer" },
            new() { Name = "Bob Johnson", Role = "Tester" },
            new() { Name = "Jane Smith", Role = "Designer" }
        }.AsQueryable();
    }

    public class Member
    {
        public string Name { get; set; }

        public string Role { get; set; }
    }
}
