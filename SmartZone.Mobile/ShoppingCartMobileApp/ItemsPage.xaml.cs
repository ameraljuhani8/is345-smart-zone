using Microsoft.Data.SqlClient;

namespace ShoppingCartMobileApp;

public partial class ItemsPage : ContentPage
{
    List<ItemCata> ItemC = new List<ItemCata>();
    public ItemsPage()
    {
        InitializeComponent();
        ItemC.Add(new ItemCata
        { cataTitle = "Apple Phones", ImageUrl = "category_apple.png", cata = 1 });
        ItemC.Add(new ItemCata
        { cataTitle = "Android Phones", ImageUrl = "category_android.png", cata = 2 });
        ItemC.Add(new ItemCata
        { cataTitle = "Samsung Phones", ImageUrl = "category_samsung.jpg", cata = 3 });

        collView.ItemsSource = ItemC;

    }
    void OnCollectionViewSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ItemCata current = (e.CurrentSelection.FirstOrDefault() as ItemCata);
        if (current == null) return;

        List<Item> Items = new List<Item>();
        SqlConnection con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=IS345_StoreDB;Integrated Security=True;Connect Timeout=30;Encrypt=True");
        String sql = "SELECT * FROM items where category = '" + current.cata + "'";
        SqlCommand comm = new SqlCommand(sql, con);
        con.Open();
        SqlDataReader reader = comm.ExecuteReader();
        while (reader.Read())
        {
            Items.Add(new Item
            {
                Id = (int)reader["Id"],
                Title = (string)reader["name"],
                Price = Convert.ToDouble(reader["price"]),
                info = (string)reader["description"],
                ImageUrl = "https://localhost:55219/images/" + (string)reader["imgfile"],
                //ImageUrl = (string)reader["imgfile"],
                quant = Convert.ToInt32(reader["quantity"])
            });
        }
        reader.Close();
        con.Close();
        myListView.ItemsSource = Items;
    }
    private void myListView_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        Item selectedItem = e.SelectedItem as Item;
        if (selectedItem == null) return;
        selectedItem.quant = 1;
        Navigation.PushAsync(new CartPage(selectedItem));
    }
}