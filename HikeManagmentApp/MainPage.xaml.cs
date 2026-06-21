using System.Collections.ObjectModel;

namespace HikeManagmentApp
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        App thisApp = Microsoft.Maui.Controls.Application.Current as App;
        private MySQLiteDatabase myDB;
        public MainPage()
        {
            InitializeComponent();
            this.cbxLocation.Items.Add("USA");
            this.cbxLocation.Items.Add("VietNam");
            this.cbxLocation.Items.Add("France");
            this.cbxLocation.Items.Add("London");
            thisApp.HikeList = new ObservableCollection<Hike>();
            myDB = new MySQLiteDatabase();
        }
        private async void btnSubmit_Clicked(object sender, EventArgs e)
        {
            var response = await DisplayAlertAsync("Confirmation", "Do you want to sumit?", "OK", "Cancel");
            if (response)
            {
                Hike p = new Hike(count++, this.txtName.Text, this.cbxLocation.SelectedItem.ToString(),
                                        this.dtpDateofHike.Date, this.swtParking.IsToggled,
                                        this.txtLength.Text, this.cbxDifficulty.SelectedItem.ToString(),
                                        this.txtDescription.Text);
                thisApp.HikeList.Add(p);
                myDB.insertHike(p);
                await DisplayAlertAsync("Information", "Information submitted", "OK");
            }
            SemanticScreenReader.Announce(btnSubmit.Text);
        }
        private void btnView_Clicked(object sender, EventArgs e)
        {
            Navigation.PushModalAsync(new HikeList(), true);
        }
        private void btnLoad_Hiker_Clicked(object sender, EventArgs e)
        {
            thisApp.HikeList = myDB.loadHike();
        }

    }
}
