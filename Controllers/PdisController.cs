using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using ODataLab.Models;

namespace ODataLab.Controllers;

public class PdisController : ODataController
{
    private static readonly List<Pdi> _pdis =
    [
        new Pdi
        {
            Id = 1,
            Titulo = "Desenvolvimento em Liderança",
            Descricao = "Aprimorar habilidades de liderança e gestão de equipes",
            Responsavel = "João Silva",
            DataInicio = new DateTime(2026, 1, 1),
            Status = StatusPdi.EmAndamento,
            AreaDesenvolvimento = "Soft Skills",
            PrioridadeNivel = 1,
            Acoes =
            [
                new Acao { Id = 1, PdiId = 1, Descricao = "Curso de liderança", DataPrevista = new DateTime(2026, 3, 1), Concluida = true, DataConclusao = new DateTime(2026, 2, 28) },
                new Acao { Id = 2, PdiId = 1, Descricao = "Mentoria com líder sênior", DataPrevista = new DateTime(2026, 6, 1), Concluida = false }
            ]
        },
        new Pdi
        {
            Id = 2,
            Titulo = "Certificação .NET",
            Descricao = "Obter certificação Microsoft em .NET",
            Responsavel = "Maria Santos",
            DataInicio = new DateTime(2026, 2, 1),
            Status = StatusPdi.EmAndamento,
            AreaDesenvolvimento = "Tecnologia",
            PrioridadeNivel = 2,
            Acoes =
            [
                new Acao { Id = 3, PdiId = 2, Descricao = "Estudar módulo ASP.NET Core", DataPrevista = new DateTime(2026, 4, 1), Concluida = false },
                new Acao { Id = 4, PdiId = 2, Descricao = "Realizar exame de certificação", DataPrevista = new DateTime(2026, 7, 1), Concluida = false }
            ]
        },
        new Pdi
        {
            Id = 3,
            Titulo = "Inglês Avançado",
            Descricao = "Atingir nível C1 em inglês",
            Responsavel = "Pedro Costa",
            DataInicio = new DateTime(2025, 10, 1),
            DataConclusao = new DateTime(2026, 4, 30),
            Status = StatusPdi.Concluido,
            AreaDesenvolvimento = "Idiomas",
            PrioridadeNivel = 1,
            Acoes =
            [
                new Acao { Id = 5, PdiId = 3, Descricao = "Aulas particulares", DataPrevista = new DateTime(2026, 3, 1), Concluida = true, DataConclusao = new DateTime(2026, 3, 1) },
                new Acao { Id = 6, PdiId = 3, Descricao = "Teste de proficiência", DataPrevista = new DateTime(2026, 4, 15), Concluida = true, DataConclusao = new DateTime(2026, 4, 20) }
            ]
        }
    ];

    [EnableQuery]
    public ActionResult<IEnumerable<Pdi>> Get()
    {
        return Ok(_pdis);
    }

    [EnableQuery]
    public ActionResult<Pdi> Get(int key)
    {
        var pdi = _pdis.FirstOrDefault(p => p.Id == key);
        if (pdi == null)
        {
            return NotFound();
        }
        return Ok(pdi);
    }

    public ActionResult Post([FromBody] Pdi pdi)
    {
        pdi.Id = _pdis.Count == 0 
            ? 1
            : _pdis.Max(p => p.Id) + 1;
            
        _pdis.Add(pdi);
        return Created(pdi);
    }

    public ActionResult Put(int key, [FromBody] Pdi updatedPdi)
    {
        var pdi = _pdis.FirstOrDefault(p => p.Id == key);
        if (pdi == null)
        {
            return NotFound();
        }

        pdi.Titulo = updatedPdi.Titulo;
        pdi.Descricao = updatedPdi.Descricao;
        pdi.Responsavel = updatedPdi.Responsavel;
        pdi.DataInicio = updatedPdi.DataInicio;
        pdi.DataConclusao = updatedPdi.DataConclusao;
        pdi.Status = updatedPdi.Status;
        pdi.AreaDesenvolvimento = updatedPdi.AreaDesenvolvimento;
        pdi.PrioridadeNivel = updatedPdi.PrioridadeNivel;

        return Updated(pdi);
    }

    public ActionResult Delete(int key)
    {
        var pdi = _pdis.FirstOrDefault(p => p.Id == key);
        if (pdi == null)
        {
            return NotFound();
        }

        _pdis.Remove(pdi);
        return NoContent();
    }
}
