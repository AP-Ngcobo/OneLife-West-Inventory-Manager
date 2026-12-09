using Microsoft.Data.Sqlite;
using OneLife_West_Inventory_Manager;
using System.Data;

namespace OneLife_West_Inventory_Manager
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (DatabaseHelper.TestConnection())
            {
                MessageBox.Show("Database connected successfully!");

                LoadInventory();

                MessageBox.Show("Rows loaded: " +
                    Inventory_dgv.Rows.Count);
            }
            else
            {
                MessageBox.Show("Database connection failed!");
            }
        }




        private void LoadInventory()
        {
            DataTable inventoryTable = DatabaseHelper.GetInventory();

            Inventory_dgv.AutoGenerateColumns = true;
            Inventory_dgv.DataSource = inventoryTable;

            
            Inventory_dgv.Columns["ItemID"].HeaderText = "Item ID";
            Inventory_dgv.Columns["ItemName"].HeaderText = "Item";
            Inventory_dgv.Columns["ItemDescription"].HeaderText = "Item Description";
            Inventory_dgv.Columns["Quantity"].HeaderText = "Quantity";
            Inventory_dgv.Columns["Condition"].HeaderText = "Condition";

           
            Inventory_dgv.Columns["ItemID"].Visible = true;
            Inventory_dgv.Columns["ItemID"].ReadOnly = true;
            Inventory_dgv.Columns["ItemID"].DefaultCellStyle.NullValue = null;

            
            Inventory_dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            Inventory_dgv.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            Inventory_dgv.MultiSelect = false;
            Inventory_dgv.ReadOnly = false;
            Inventory_dgv.AllowUserToAddRows = true;
            Inventory_dgv.AllowUserToDeleteRows = true;

            
            int conditionIndex = Inventory_dgv.Columns["Condition"].Index;

            Inventory_dgv.Columns.Remove("Condition");

            DataGridViewComboBoxColumn conditionColumn =
                new DataGridViewComboBoxColumn();

            conditionColumn.Name = "Condition";
            conditionColumn.HeaderText = "Condition";
            conditionColumn.DataPropertyName = "Condition";

            conditionColumn.Items.AddRange(
                "Excellent",
                "Good",
                "Fair",
                "Poor",
                "Damaged"
            );

            Inventory_dgv.Columns.Insert(conditionIndex, conditionColumn);
        }

        private void SaveItem_btn_Click(object sender, EventArgs e)
        {
            try
            {
                Inventory_dgv.EndEdit();

                int insertedCount = 0;
                int updatedCount = 0;

                foreach (DataGridViewRow row in Inventory_dgv.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    if (row.DataBoundItem is not DataRowView dataRowView)
                        continue;

                    DataRow dataRow = dataRowView.Row;

                    
                    if (dataRow.RowState != DataRowState.Added &&
                        dataRow.RowState != DataRowState.Modified)
                    {
                        continue;
                    }

                    string itemName = Convert.ToString(
                        row.Cells["ItemName"].Value)?.Trim() ?? "";

                    string itemDescription = Convert.ToString(
                        row.Cells["ItemDescription"].Value)?.Trim() ?? "";

                    string condition = Convert.ToString(
                        row.Cells["Condition"].Value)?.Trim() ?? "Good";

                    if (string.IsNullOrWhiteSpace(itemName))
                    {
                        MessageBox.Show("Please enter an item name.");
                        return;
                    }

                    if (!int.TryParse(
                        Convert.ToString(row.Cells["Quantity"].Value),
                        out int quantity))
                    {
                        MessageBox.Show("Please enter a valid quantity.");
                        return;
                    }

                    if (quantity < 0)
                    {
                        MessageBox.Show("Quantity cannot be negative.");
                        return;
                    }

                    if (dataRow.RowState == DataRowState.Added)
                    {
                        DatabaseHelper.InsertInventoryItem(
                            itemName,
                            itemDescription,
                            quantity,
                            condition);

                        insertedCount++;
                    }
                    else if (dataRow.RowState == DataRowState.Modified)
                    {
                        int itemID = Convert.ToInt32(
                            row.Cells["ItemID"].Value);

                        DatabaseHelper.UpdateInventoryItem(
                            itemID,
                            itemName,
                            itemDescription,
                            quantity,
                            condition);

                        updatedCount++;
                    }
                }

                LoadInventory();

                MessageBox.Show(
                    $"{insertedCount} new item(s) added.\n" +
                    $"{updatedCount} existing item(s) updated.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error saving inventory items:\n" + ex.Message);
            }
        }

        private void DeleteButton_btn_Click(object sender, EventArgs e)
        {

            try
            {
                
                if (Inventory_dgv.CurrentRow == null ||
                    Inventory_dgv.CurrentRow.IsNewRow)
                {
                    MessageBox.Show("Please select an inventory item to delete.");
                    return;
                }

                
                int itemID = Convert.ToInt32(
                    Inventory_dgv.CurrentRow.Cells["ItemID"].Value);

                string itemName = Convert.ToString(
                    Inventory_dgv.CurrentRow.Cells["ItemName"].Value) ?? "this item";

                
                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to delete '{itemName}'?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                    return;

                
                DatabaseHelper.DeleteInventoryItem(itemID);

                
                LoadInventory();

                MessageBox.Show(
                    $"'{itemName}' was deleted successfully!",
                    "Delete Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error deleting inventory item:\n" + ex.Message);
            }
        }



        private void SearchItem_txb_TextChanged(object sender, EventArgs e)
        {
            try
            {
                string searchTerm = SearchItem_txb.Text.Trim();

                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    LoadInventory();
                    return;
                }

                DataTable searchResults =
                    DatabaseHelper.SearchInventory(searchTerm);

                Inventory_dgv.DataSource = searchResults;

                
                Inventory_dgv.Columns["ItemID"].Visible = true;
                Inventory_dgv.Columns["ItemID"].ReadOnly = true;

                Inventory_dgv.Columns["ItemName"].HeaderText = "Item";
                Inventory_dgv.Columns["ItemDescription"].HeaderText = "Item Description";
                Inventory_dgv.Columns["Quantity"].HeaderText = "Quantity";
                Inventory_dgv.Columns["Condition"].HeaderText = "Condition";

                Inventory_dgv.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                Inventory_dgv.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                Inventory_dgv.MultiSelect = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error searching inventory:\n" + ex.Message);
            }
        }


        private void Inventory_dgv_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                DeleteButton_btn_Click(sender, e);
            }
        }




    }
}


