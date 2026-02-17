using di.proyecto.clase._2025.Backend.Modelos;
using di.proyecto.clase._2025.Backend.Servicios;
using di.proyecto.clase._2025.MVVM.Base;
using DI.tema2.ejercicio7.Frontend.Mensajes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace di.proyecto.clase._2025.MVVM
{
    public class MVEspacios : MVBase
    {
        //Repositorios necesarios para cargar los datos de la vista
        private EspacioRepository _espacioRepository;
        //private GenericRepository<Espacio> _genericRepository;
        private UsuarioRepository _usuarioRepository;
        private ArticuloRepository _articuloRepository;
        //private GenericRepository<Departamento> _departamentoRepository;
        private DepartamentoRepository _departamentoRepository;
        private ModeloArticuloRepository _modeloArticuloRespository;

        //private DepartamentoRepository _departamentoRepository;
        //listas para almacenar los datos de la vista
        private List<Espacio> _espacios;
        private List<Departamento> _listaDepartamentos;
        private List<Usuario> _listaUsuarios;
        private List<Modeloarticulo> _listaModelos;
        private List<string> _listaEstados;
        private Articulo _articuloSeleccionado;

        public List<Espacio> listaEspacios => _espacios;
        public List<Departamento> listaDepartamentos => _listaDepartamentos;
        public List<Usuario> listaUsuarios => _listaUsuarios;
        public List<Modeloarticulo> listaModelos => _listaModelos;

        public List<string> listaEstados => _listaEstados;

        public Articulo articuloSeleccionado
        {
            get => _articuloSeleccionado;
            set
            {
                _articuloSeleccionado = value;
                OnPropertyChanged(nameof(articuloSeleccionado));
            }
        }

        public MVEspacios(EspacioRepository espacioRepository, DepartamentoRepository departamentoRepository, ArticuloRepository articuloRepository,
            UsuarioRepository usuarioRepository, ModeloArticuloRepository modeloArticuloRespository)
        {
            _espacioRepository = espacioRepository;
            _departamentoRepository = departamentoRepository;
            _articuloRepository = articuloRepository;
            _usuarioRepository = usuarioRepository;
            _modeloArticuloRespository = modeloArticuloRespository;
        }


        public async Task Inicializa()
        {
            try
            {
                _listaDepartamentos = await _departamentoRepository.GetAllAsync();
                _listaUsuarios = await _usuarioRepository.GetAllAsync();
                _listaModelos = await _modeloArticuloRespository.GetAllAsync();
                //_listaEstados = _articuloRepository.GetEstados();
                _espacios = await _espacioRepository.GetAllAsync();
            }
            catch (Exception ex)
            {
                MensajeError.Mostrar("ADMINISTRACION", "Error al cargar los datos");
            }
        }
    }

}
