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
    public class MVDepartamentos : MVBase
    {
        private DepartamentoRepository _departamentoRepository;
        private List<Departamento> _departamentos;

        public List<Departamento> listaDepartamentos => _departamentos;

        public MVDepartamentos(DepartamentoRepository departamentoRepository)
        {
            _departamentoRepository = departamentoRepository;

        }

        public async Task Inicializa()
        {
            try
            {
                _departamentos = await _departamentoRepository.GetAllAsync();
            }
            catch (Exception ex)
            {
                MensajeError.Mostrar("ADMINISTRACION", "Error al cargar los datos");
            }
        }
    } 
}
