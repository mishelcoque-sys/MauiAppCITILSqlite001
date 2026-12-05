using MauiAppCITILSqlite001.Entidades;
using MauiAppCITILSqlite001.Persistencia;

namespace MauiAppCITILSqlite001;

public partial class ProductosPage : ContentPage
{
    Productos productos;
    Persistencia.Categorias categorias;
    List<Categoria> listaCategorias;

    // NUEVO: recibe categoriaId (opcional) para seleccionar la categoria automaticamente
    public ProductosPage(Producto producto, string nombreBdd, int categoriaId = 0)
    {
        InitializeComponent();

        productos = new Productos(nombreBdd);
        categorias = new Persistencia.Categorias(nombreBdd);
        listaCategorias = categorias.Leer();

        if (producto != null)
        {
            // modo edicion
            txtId.Text = producto.Id.ToString();
            txtNombre.Text = producto.Nombre;
            txtDescripcion.Text = producto.Descripcion;
            txtPrecio.Text = producto.Precio.ToString();
            txtStock.Text = producto.Stock.ToString();
            pickerCategoria.ItemsSource = listaCategorias;
            pickerCategoria.SelectedItem = listaCategorias.FirstOrDefault(c => c.Id == producto.CategoriaId);
        }
        else
        {
            // modo nuevo registro
            txtId.Text = "";
            txtNombre.Text = "";
            txtDescripcion.Text = "";
            txtPrecio.Text = "";
            txtStock.Text = "";
            pickerCategoria.ItemsSource = listaCategorias;

            // NUEVO: selecciona la categoria que viene desde CategoriasPage
            pickerCategoria.SelectedItem = listaCategorias.FirstOrDefault(c => c.Id == categoriaId);
        }
    }

    private void cmdConsultar_Clicked(object sender, EventArgs e)
    {
        try
        {
            var producto = productos.LeerPorId(int.Parse(txtId.Text));
            if (producto != null)
            {
                txtNombre.Text = producto.Nombre;
                txtDescripcion.Text = producto.Descripcion;
                txtPrecio.Text = producto.Precio.ToString();
                txtStock.Text = producto.Stock.ToString();
                pickerCategoria.SelectedItem = listaCategorias.FirstOrDefault(c => c.Id == producto.CategoriaId);
            }
            else
            {
                DisplayAlertAsync("Error", "Producto no encontrado", "OK");
            }
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private void cmdInsertar_Clicked(object sender, EventArgs e)
    {
        try
        {
            // NUEVO: aviso si no se eligio categoria
            if (pickerCategoria.SelectedItem == null)
            {
                DisplayAlertAsync("Aviso", "Seleccione una categoria", "OK");
                return;
            }

            var nuevoProducto = productos.Crear(
                txtNombre.Text,
                txtDescripcion.Text,
                double.Parse(txtPrecio.Text),
                int.Parse(txtStock.Text),
                ((Categoria)pickerCategoria.SelectedItem).Id
            );

            txtId.Text = nuevoProducto.Id.ToString();
            DisplayAlertAsync("Proceso Ok", "Producto insertado correctamente", "OK");
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private void cmdActualizar_Clicked(object sender, EventArgs e)
    {
        try
        {
            // NUEVO: aviso si no se eligio categoria
            if (pickerCategoria.SelectedItem == null)
            {
                DisplayAlertAsync("Aviso", "Seleccione una categoria", "OK");
                return;
            }

            bool actualizado = productos.Actualizar(
                int.Parse(txtId.Text),
                txtNombre.Text,
                txtDescripcion.Text,
                double.Parse(txtPrecio.Text),
                int.Parse(txtStock.Text),
                ((Categoria)pickerCategoria.SelectedItem).Id
            );

            if (actualizado)
                DisplayAlertAsync("Proceso Ok", "Producto actualizado correctamente", "OK");
            else
                DisplayAlertAsync("Error", "No se pudo actualizar el producto", "OK");
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private void cmdEliminar_Clicked(object sender, EventArgs e)
    {
        try
        {
            var eliminado = productos.Eliminar(int.Parse(txtId.Text));
            if (eliminado)
            {
                txtId.Text = "";
                txtNombre.Text = "";
                txtDescripcion.Text = "";
                txtPrecio.Text = "";
                txtStock.Text = "";
                pickerCategoria.SelectedItem = null;
                DisplayAlertAsync("Proceso Ok", "Producto eliminado correctamente", "OK");
            }
            else
                DisplayAlertAsync("Error", "Producto no encontrado", "OK");
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private void cmdVolver_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}