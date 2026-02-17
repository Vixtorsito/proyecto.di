using di.proyecto.clase._2025.Backend.Modelos;
using di.proyecto.clase._2025.Backend.Servicios;
using di.proyecto.clase._2025.MVVM.Base;
using DI.tema2.ejercicio7.Frontend.Mensajes;
using System.Windows;
using System.Windows.Data;

namespace di.proyecto.clase._2025.MVVM
{
    public class MVArticulo : MVBase
    {
        #region Campos y propiedades privadas
        /// <summary>
        /// Objeto que guarda el modelo de artículo actual
        /// Está vinculado a la vista para mostrar y editar los datos del artículo
        /// </summary>
        private Modeloarticulo _modeloArticulo;

        private Articulo _articulo;

        /// <summary>
        /// Repositorio para gestionar las operaciones de datos relacionadas con los modelos de artículo
        /// </summary>
        private ModeloArticuloRepository _modeloArticuloRepository;
        /// <summary>
        /// Repositorio para gestionar las operaciones de datos relacionadas con los tipos de artículo
        /// </summary>
        private TipoArticuloRepository _tipoArticuloRepository;
        /// <summary>
        /// lista de tipos de artículos disponibles
        /// </summary>

        private UsuarioRepository _usuarioRepository;

        private ArticuloRepository _articuloRepository;

        private DepartamentoRepository _departamentoRepository;

        private EspacioRepository _espacioRepository;

        private Resultado _resultadoGuardarArticulo;

        private List<Predicate<Modeloarticulo>> _criterios;
        private List<Predicate<Articulo>> _criteriosArticulo;

        private Predicate<Modeloarticulo> _criterioTipoArticulo;
        private Predicate<Articulo> _criterioEspacio;

        private Predicate<object> _predicadoFiltros;
        private Predicate<object> _predicadoFiltrosArticulo;
        private Predicate<Modeloarticulo> _criterioNombreTipo;

        private Predicate<Articulo> _criterioNumserie;
        private Predicate<Articulo> _criterioFechaAlta;
        private Predicate<Articulo> _criterioNumPrestamos;

        private string _textoNombre;
        private string _textoNumserie;
        private int? _sliderNumPrestamos;

        private int _sliderMaxNumPrestamos;

        private DateTime? _fechaInicial;
        private DateTime? _fechaFinal;

        private Tipoarticulo _tipoArticuloSeleccionado;
        private Espacio _espacioSeleccionado;

        private List<Tipoarticulo> _listaTipoArticulos;
        private List<Usuario> _listaUsuarios;
        private List<Departamento> _listaDepartamentos;
        private List<Espacio> _listaEspacios; 
        private List<Modeloarticulo> _listaModelosArticulos; 
        private List<Articulo> _listaArticulos; 

        #endregion
        #region Getters y Setters
        public List<Tipoarticulo> listaTiposArticulos => _listaTipoArticulos;
        public List<Espacio> listaEspacios => _listaEspacios;
        public List<Usuario> listaUsuarios => _listaUsuarios;
        public List<Departamento> listaDepartamentos => _listaDepartamentos;
        public Espacio espacioSeleccionado
        {
            get => _espacioSeleccionado;
            set => SetProperty(ref _espacioSeleccionado, value);
        }
        public ListCollectionView listaModelosArticulos { get; set; }
        public ListCollectionView listaArticulos { get; set; }

        public Tipoarticulo tipoArticuloSeleccionado
        {
            get => _tipoArticuloSeleccionado;
            set => SetProperty(ref _tipoArticuloSeleccionado, value);
        }

        public string textoNombre
        {
            get => _textoNombre;
            set => SetProperty(ref _textoNombre, value);
        }

        public string textoNumserie
        {
            get => _textoNumserie;
            set => SetProperty(ref _textoNumserie, value);
        }

        public Modeloarticulo modeloArticulo
        {
            get => _modeloArticulo;
            set => SetProperty(ref _modeloArticulo, value);
        }

        public Articulo articulo
        {
            get => _articulo;
            set => SetProperty(ref _articulo, value);
        }

        public Resultado resultadoGuardarArticulo
        {
            get => _resultadoGuardarArticulo;
            set => SetProperty(ref _resultadoGuardarArticulo, value);
        }

        public int? sliderNumPrestamos
        {
            get => _sliderNumPrestamos;
            set => SetProperty(ref _sliderNumPrestamos, value);
        }

        public int sliderMaxNumPrestamos
        {
            get => _sliderMaxNumPrestamos;
            set => SetProperty(ref _sliderMaxNumPrestamos, value);
        }

        public DateTime? FechaInicial
        {
            get => _fechaInicial;
            set => SetProperty(ref _fechaInicial, value);
        }

        public DateTime? FechaFinal
        {
            get => _fechaFinal;
            set => SetProperty(ref _fechaFinal, value);
        }

        #endregion
        // Aquí puedes añadir propiedades y métodos específicos para el ViewModel de Artículo
        public MVArticulo(ModeloArticuloRepository modeloArticuloRepository,
                          TipoArticuloRepository tipoArticuloRepository,
                          UsuarioRepository usuarioRepository,
                          ArticuloRepository articuloRepository,
                          DepartamentoRepository departamentoRepository,
                          EspacioRepository espacioRepository) 
        {
            _modeloArticuloRepository = modeloArticuloRepository;
            _tipoArticuloRepository = tipoArticuloRepository;
            _usuarioRepository = usuarioRepository;
            _articuloRepository = articuloRepository;
            _departamentoRepository = departamentoRepository;
            _espacioRepository = espacioRepository;
        }

        public async Task Inicializa()
        {
            try
            {
                await InicializaListas();
                InicializaCriterios();
                _predicadoFiltros = new Predicate<object>(FiltroCriterios);
                _predicadoFiltrosArticulo = new Predicate<object>(FiltroCriteriosArticulo);
            }
            catch (Exception ex)
            {
                MensajeError.Mostrar("GESTIÓN ARTÍCULOS", "Error al cargar los tipos de artículos\n" +
                    "No puedo conectar con la base de datos", 0);
            }
        }

        public async Task<bool> GuardarModeloArticuloAsync()
        {
            bool correcto = true;
            try
            {
                if (modeloArticulo.Idmodeloarticulo == 0)
                {
                    // Nuevo modelo de artículo
                    await _modeloArticuloRepository.AddAsync(modeloArticulo);
                }
                else
                {
                    // Actualizar modelo de artículo existente
                    await _modeloArticuloRepository.UpdateAsync(modeloArticulo);
                }
            }
            catch (Exception ex)
            {
                // Capturamos la excepción y la registramos en el log
                correcto = false;
            }
            return correcto;
        }


       public enum Resultado
        {
            Correcto,
            ErrorInsert,
            ErrorNumSerieDuplicado
        }

        public async Task<Resultado> GuardarArticuloAsync()
        {
            _resultadoGuardarArticulo = Resultado.Correcto;

            try
            {

                bool numSerieUnico = await _articuloRepository.IsNumserieUniqueAsync(articulo.Numserie);
                if (!numSerieUnico)
                {
                    _resultadoGuardarArticulo = Resultado.ErrorNumSerieDuplicado;
                } else
                {
                    if (articulo.Idarticulo == 0)
                    {

                        IEnumerable<Articulo> allArticulos = await _articuloRepository.GetAllAsync();
                        var codigo = allArticulos.Last<Articulo>().Idarticulo + 1;
                        articulo.Idarticulo = 5009;

                        await _articuloRepository.AddAsync(articulo);
                    }
                    else
                    {
                        await _articuloRepository.UpdateAsync(articulo);
                    }
                }
            }
            catch (Exception ex)
            {
                // Capturamos la excepción y la registramos en el log
                MessageBox.Show("Error al guardar el artículo:\n" + ex.Message, "GESTIÓN ARTÍCULOS", MessageBoxButton.OK, MessageBoxImage.Error);
                _resultadoGuardarArticulo = Resultado.ErrorInsert;
            }
            return _resultadoGuardarArticulo;
        }

        public void Filtrar()
        {
            AddCriterios();
            listaModelosArticulos.Filter = _predicadoFiltros; 
            listaArticulos.Filter = _predicadoFiltrosArticulo;
        }



        public void LimpiarFiltros()
        {
            tipoArticuloSeleccionado = null;
            espacioSeleccionado = null;
            textoNombre = string.Empty;
            listaModelosArticulos.Filter = null;
            textoNumserie = string.Empty;
            FechaFinal = null;
            FechaInicial = null;
            listaArticulos.Filter = null;
            sliderNumPrestamos = null;

        }

        #region Metodos privados
        private void InicializaCriterios() 
        {
            _criterioTipoArticulo = new Predicate<Modeloarticulo>(m => m.TipoNavigation != null && m.TipoNavigation.Equals(_tipoArticuloSeleccionado));
            _criterioNombreTipo = new Predicate<Modeloarticulo>(m => !string.IsNullOrEmpty(_textoNombre) && m.Nombre!.ToLower().Contains(_textoNombre.ToLower()));
            _criterioEspacio = new Predicate<Articulo>(a => a.EspacioNavigation != null && a.EspacioNavigation.Equals(_espacioSeleccionado));
            _criterioNumserie = new Predicate<Articulo>(a => !string.IsNullOrEmpty(_textoNumserie) && a.Numserie!.ToLower().Contains(_textoNumserie.ToLower()));
            _criterioNumPrestamos = new Predicate<Articulo>(a =>
            {
                if (!_sliderNumPrestamos.HasValue)
                    return true;
                int numPrestamos = a.Salida.Count;
                return numPrestamos == _sliderNumPrestamos.Value;
            });

            _criterioFechaAlta = new Predicate<Articulo>(a =>
            {
                if (!a.Fechaalta.HasValue)
                    return false;

                bool cumpleInicio = !FechaInicial.HasValue || a.Fechaalta.Value >= FechaInicial.Value;
                bool cumpleFin = !FechaFinal.HasValue || a.Fechaalta.Value <= FechaFinal.Value;

                return cumpleInicio && cumpleFin;
            });

        }

        private async Task InicializaListas() 
        {
            _listaTipoArticulos = await GetAllAsync<Tipoarticulo>(_tipoArticuloRepository);
            _listaUsuarios = await GetAllAsync<Usuario>(_usuarioRepository);
            _listaDepartamentos = await GetAllAsync<Departamento>(_departamentoRepository);
            _listaEspacios = await GetAllAsync<Espacio>(_espacioRepository);
            _listaModelosArticulos = await GetAllAsync<Modeloarticulo>(_modeloArticuloRepository);
            _listaArticulos = await GetAllAsync<Articulo>(_articuloRepository);
            listaModelosArticulos = new ListCollectionView(_listaModelosArticulos);
            listaArticulos = new ListCollectionView(_listaArticulos);

            _criterios = new List<Predicate<Modeloarticulo>>();
            _criteriosArticulo = new List<Predicate<Articulo>>();
        }

        private void AddCriterios() 
        {
            _criterios.Clear();
            if (tipoArticuloSeleccionado != null)
            {
                _criterios.Add(_criterioTipoArticulo);
            }

            if (!string.IsNullOrEmpty(_textoNombre))
            {
                _criterios.Add(_criterioNombreTipo);
            }

            if (!string.IsNullOrEmpty(_textoNumserie))
            {
                _criteriosArticulo.Add(_criterioNumserie);
            }

            if (espacioSeleccionado != null)
            {
                _criteriosArticulo.Add(_criterioEspacio);
            }

            if (sliderNumPrestamos != null)
            {
                _criteriosArticulo.Add(_criterioNumPrestamos);
            }

            if (FechaInicial.HasValue || FechaFinal.HasValue)
            {
                _criteriosArticulo.Add(_criterioFechaAlta);
            }

        }

        private bool FiltroCriterios(object item)
        {
            bool correcto = true;
            Modeloarticulo modelo = (Modeloarticulo)item;
            if(_criterios != null)
            {
                correcto = _criterios.TrueForAll(x => x(modelo));
            }
            return correcto;
        }

        private bool FiltroCriteriosArticulo(object item)
        {
            bool correcto = true;
            Articulo articulo = (Articulo)item;
            if (_criteriosArticulo != null)
            {
                correcto = _criteriosArticulo.TrueForAll(x => x(articulo));
            }
            return correcto;
        }

        #endregion
    }
}
