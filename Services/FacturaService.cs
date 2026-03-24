using GESFactura.Context;
using GESFactura.DTOs;
using GESFactura.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GESFactura.Services
{
    public class FacturaService
    {
        private readonly AppDBContext _context;

        public FacturaService(AppDBContext context)
        {
            _context = context;
        }

        public async Task<List<FacturaDTO>> ListaFacturas()
        {
            var facturasDTO = new List<FacturaDTO>();
            List<Factura>? facturas;
            string data = string.Empty;

            try
            {
                data = await LeerFacturas();
                facturas = JsonSerializer.Deserialize<List<Factura>>(data);

                foreach (var item in facturas)
                {
                    var total = item.DetalleFactura.Sum(d => d.TotalProducto);
                    facturasDTO.Add(new FacturaDTO
                    {
                        NumeroDocumento = item.NumeroDocumento,
                        RUTVendedor = item.RUTVendedor,
                        DvVendedor = item.DvVendedor,
                        RUTComprador = item.RUTComprador,
                        DvComprador = item.DvComprador,
                        DireccionComprador = item.DireccionComprador,
                        ComunaComprador = item.ComunaComprador,
                        RegionComprador = item.RegionComprador,
                        DetalleFactura = item.DetalleFactura.Select(det => new DetalleFacturaDTO
                        {
                            CantidadProducto = det.CantidadProducto,
                            TotalProducto = det.TotalProducto,
                            Producto = new Producto
                            {
                                Descripcion = det.Producto.Descripcion,
                                Valor = det.Producto.Valor
                            }
                        }).ToList(),
                        TotalFactura = total
                    });
                }
            }
            catch (Exception ex)
            {
                return null;                
            }

            return (facturasDTO);
        }

        
        public async Task<List<FacturaDTO>> ObtenerFacturasCompradorPorRut(string rutComprador)
        {
            var facturasDTO = new List<FacturaDTO>();
            List<Factura>? facturas;
            string data = string.Empty;

            try
            {
                data = await LeerFacturas();
                facturas = JsonSerializer.Deserialize<List<Factura>>(data);

                var facturasPorComprador = facturas?
                    .Where(f => f.RUTComprador.ToString().Replace(".","") == rutComprador.Replace(".",""))
                    .ToList();

                foreach (var item in facturasPorComprador)
                {
                    var total = item.DetalleFactura.Sum(d => d.TotalProducto);
                    facturasDTO.Add(new FacturaDTO
                    {
                        NumeroDocumento = item.NumeroDocumento,
                        RUTVendedor = item.RUTVendedor,
                        DvVendedor = item.DvVendedor,
                        RUTComprador = item.RUTComprador,
                        DvComprador = item.DvComprador,
                        DireccionComprador = item.DireccionComprador,
                        ComunaComprador = item.ComunaComprador,
                        RegionComprador = item.RegionComprador,
                        DetalleFactura = item.DetalleFactura.Select(det => new DetalleFacturaDTO
                        {
                            CantidadProducto = det.CantidadProducto,
                            TotalProducto = det.TotalProducto,
                            Producto = new Producto
                            {
                                Descripcion = det.Producto.Descripcion,
                                Valor = det.Producto.Valor
                            }
                        }).ToList(),
                        TotalFactura = total
                    });
                }
            }
            catch (Exception ex)
            {
                return null;
            }

            return (facturasDTO);
        }
        
        public async Task<string> ObtenerCompradorTieneMasCompras()
        {
            string data = string.Empty;
            List<Factura>? facturas;
            string rutComprador = string.Empty;

            try
            {
                data = LeerFacturas().Result;
                facturas = JsonSerializer.Deserialize<List<Factura>>(data);

                var comprador = facturas?
                    .GroupBy(f => f.RUTComprador)
                    .Select(g => new
                    {
                        RUTComprador = g.Key,
                        TotalCompras = g.Count()
                    })
                    .OrderByDescending(x => x.TotalCompras)
                    .FirstOrDefault();

                rutComprador = comprador != null ? "Rut Comprador: " + comprador.RUTComprador.ToString() + " - Total Compras: " + comprador.TotalCompras : string.Empty;

            }
            catch (Exception ex)
            {
                return "Error al ObtenerCompradorTieneMasCompras: " + ex.Message;
            }

            return rutComprador;
        }

        
        public async Task<List<CompradorDTO>> ListaCompradores()
        {
            string data = string.Empty;
            List<Factura>? facturas;
            List<CompradorDTO> listaCompradores;
            var facturasDTO = new List<FacturaDTO>();

            try
            {
                listaCompradores = new List<CompradorDTO>();
                data = await LeerFacturas();
                facturas = JsonSerializer.Deserialize<List<Factura>>(data);

                foreach (var item in facturas)
                {
                    var total = item.DetalleFactura.Sum(d => d.TotalProducto);
                    facturasDTO.Add(new FacturaDTO
                    {
                        NumeroDocumento = item.NumeroDocumento,
                        RUTVendedor = item.RUTVendedor,
                        DvVendedor = item.DvVendedor,
                        RUTComprador = item.RUTComprador,
                        DvComprador = item.DvComprador,
                        DireccionComprador = item.DireccionComprador,
                        ComunaComprador = item.ComunaComprador,
                        RegionComprador = item.RegionComprador,
                        DetalleFactura = item.DetalleFactura.Select(det => new DetalleFacturaDTO
                        {
                            CantidadProducto = det.CantidadProducto,
                            TotalProducto = det.TotalProducto,
                            Producto = new Producto
                            {
                                Descripcion = det.Producto.Descripcion,
                                Valor = det.Producto.Valor
                            }
                        }).ToList(),
                        TotalFactura = total
                    });
                }

                var compradores = facturasDTO
                   .GroupBy(f => f.RUTComprador)
                   .Select(g => new CompradorDTO
                   {
                       RUTComprador = g.Key.ToString(),
                       TotalCompras = g.Sum(f => f.TotalFactura)
                   })
                   .OrderByDescending(x => x.TotalCompras)
                   .ToList();

                listaCompradores = compradores != null ? compradores : new List<CompradorDTO>();

            }
            catch (Exception ex)
            {
                return null;
            }

            return listaCompradores;
        }

        
        public async Task<List<FacturaDTO>> ListaFacturasPorComuna()
        {

            var facturasDTO = new List<FacturaDTO>();
            List<Factura>? facturas;
            string data = string.Empty;

            try
            {
                data = await LeerFacturas();
                facturas = JsonSerializer.Deserialize<List<Factura>>(data);

                foreach (var item in facturas)
                {
                    var total = item.DetalleFactura.Sum(d => d.TotalProducto);
                    facturasDTO.Add(new FacturaDTO
                    {
                        NumeroDocumento = item.NumeroDocumento,
                        RUTVendedor = item.RUTVendedor,
                        DvVendedor = item.DvVendedor,
                        RUTComprador = item.RUTComprador,
                        DvComprador = item.DvComprador,
                        DireccionComprador = item.DireccionComprador,
                        ComunaComprador = item.ComunaComprador,
                        RegionComprador = item.RegionComprador,
                        DetalleFactura = item.DetalleFactura.Select(det => new DetalleFacturaDTO
                        {
                            CantidadProducto = det.CantidadProducto,
                            TotalProducto = det.TotalProducto,
                            Producto = new Producto
                            {
                                Descripcion = det.Producto.Descripcion,
                                Valor = det.Producto.Valor
                            }
                        }).ToList(),
                        TotalFactura = total
                    });
                }

                facturasDTO
                    .GroupBy(f => f.ComunaComprador)
                    .Select(g => new
                    {
                        Comuna = g.Key,
                        Facturas = g.ToList()
                    })
                    .ToList();
                
            }
            catch (Exception ex)
            {
                return null;
            }

            return (facturasDTO);
        }
        
        public async Task<List<FacturaDTO>> BuscarFacturaPorComuna(string numeroDoc, string comuna)
        {
            var facturasDTO = new List<FacturaDTO>();
            List<Factura>? facturas;
            string data = string.Empty;

            try
            {
                data = await LeerFacturas();
                facturas = JsonSerializer.Deserialize<List<Factura>>(data);

                var facturasPorComuna = facturas?
                    .Where(f => 
                        f.NumeroDocumento.ToString().Replace(".", "") == numeroDoc.Replace(".", "") && 
                        f.ComunaComprador.ToString().Replace(".", "") == comuna.Replace(".", "")
                     )
                    .ToList();

                foreach (var item in facturasPorComuna)
                {
                    var total = item.DetalleFactura.Sum(d => d.TotalProducto);
                    facturasDTO.Add(new FacturaDTO
                    {
                        NumeroDocumento = item.NumeroDocumento,
                        RUTVendedor = item.RUTVendedor,
                        DvVendedor = item.DvVendedor,
                        RUTComprador = item.RUTComprador,
                        DvComprador = item.DvComprador,
                        DireccionComprador = item.DireccionComprador,
                        ComunaComprador = item.ComunaComprador,
                        RegionComprador = item.RegionComprador,
                        DetalleFactura = item.DetalleFactura.Select(det => new DetalleFacturaDTO
                        {
                            CantidadProducto = det.CantidadProducto,
                            TotalProducto = det.TotalProducto,
                            Producto = new Producto
                            {
                                Descripcion = det.Producto.Descripcion,
                                Valor = det.Producto.Valor
                            }
                        }).ToList(),
                        TotalFactura = total
                    });
                }
            }
            catch (Exception ex)
            {
                return null;
            }

            return (facturasDTO);
        }

        public async Task<string> LeerFacturas()
        {
            string path = string.Empty;
            string json = string.Empty;

            try
            {
                path = Path.Combine(AppContext.BaseDirectory, "base", "JsonEjemplo.json");
                json = await File.ReadAllTextAsync(path);
            }
            catch (Exception ex)
            {
                return "Error al leer el archivo JSON: " + ex.Message;
            }
            return json;
        }
    }
}
