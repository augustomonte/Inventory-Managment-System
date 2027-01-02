using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dominio;
using negocio;


namespace negocio
{
    public class ArticuloNegocio
    {
        public List<Articulo> listar() 
        {
            List<Articulo> listaArticulos = new List<Articulo>();
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("select A.Id, Codigo, Nombre, A.Descripcion, C.Descripcion Categoria , C.Id IdCategoria, M.Descripcion Marca, M.Id IdMarca, Precio, ImagenUrl Imagen from ARTICULOS A, MARCAS M, CATEGORIAS C where A.IdMarca = M.Id and A.IdCategoria = C.Id\r\n");
                datos.ejecutarLectura();

                while (datos.Lector.Read())
                {
                    Articulo articulo = new Articulo();

                    articulo.Id = (int)datos.Lector["Id"];
                    articulo.Codigo = (string)datos.Lector["Codigo"];
                    articulo.Nombre = (string)datos.Lector["Nombre"];
                    articulo.Descripcion = (string)datos.Lector["Descripcion"];

                    articulo.Categoria = new Categoria();
                    articulo.Categoria.Descripcion = datos.Lector["Categoria"].ToString();
                    articulo.Categoria.Id = (int)datos.Lector["IdCategoria"];

                    articulo.Marca = new Marca();
                    articulo.Marca.Descripcion = (string)datos.Lector["Marca"];
                    articulo.Marca.Id = (int)datos.Lector["IdMarca"];

                    articulo.Precio = (decimal)datos.Lector["Precio"];

                    if (!(datos.Lector["Imagen"] is DBNull) ) 
                    {
                        articulo.Imagen = (string)datos.Lector["Imagen"];
                    }

                    listaArticulos.Add(articulo);
                }
                datos.cerrarConexion();
                return listaArticulos;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void agregar(Articulo nuevo) 
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("insert into ARTICULOS (Codigo, Nombre, Descripcion, IdCategoria, IdMarca, Precio, ImagenUrl) values (@codigo, @nombre, @descripcion, @idCategoria, @idMarca, @precio, @imagen)");
                datos.setearParametro("@codigo", nuevo.Codigo);
                datos.setearParametro("@nombre", nuevo.Nombre);
                datos.setearParametro("@descripcion", nuevo.Descripcion);
                datos.setearParametro("@idCategoria", nuevo.Categoria.Id);
                datos.setearParametro("@idMarca", nuevo.Marca.Id);
                datos.setearParametro("@precio", nuevo.Precio);
                datos.setearParametro("@imagen", nuevo.Imagen);

                datos.ejecutarAccion();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally 
            {
                datos.cerrarConexion();
            }
        }

        public void modificar(Articulo articulo) 
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.setearConsulta("update ARTICULOS set Codigo=@codigo, Nombre=@nombre, Descripcion=@descripcion, ImagenUrl=@urlImagen, IdMarca=@idMarca, IdCategoria=idCategoria, Precio=@precio where Id = @id");
                datos.setearParametro("@codigo", articulo.Codigo);
                datos.setearParametro("@nombre", articulo.Nombre);
                datos.setearParametro("@descripcion", articulo.Descripcion);
                datos.setearParametro("@urlImagen", articulo.Imagen);
                datos.setearParametro("@idMarca", articulo.Marca.Id);
                datos.setearParametro("@idCategoria", articulo.Categoria.Id);
                datos.setearParametro("@precio", articulo.Precio);
                datos.setearParametro("@id", articulo.Id);

                datos.ejecutarAccion();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            
        }

        public void detalle(Articulo articulo) 
        {
            AccesoDatos datos = new AccesoDatos();

            datos.setearConsulta("select Codigo, Nombre, Descripcion, Precio, ImagenUrl, IdCategoria, IdMarca from ARTICULOS where id = @id and IdCategoria = @idCategoria and IdMarca = @idMarca");
            datos.setearParametro("@id", articulo.Id);
            datos.setearParametro("@idCategoria", articulo.Categoria.Id);
            datos.setearParametro("idMarca", articulo.Marca.Id);

            datos.ejecutarLectura();
        
        }
        

    }
}
