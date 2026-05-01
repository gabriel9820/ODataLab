namespace ODataLab.Models;

public class Pdi
{
    public int Id { get; set; }
    
    public string Titulo { get; set; } = string.Empty;
    
    public string Descricao { get; set; } = string.Empty;
    
    public string Responsavel { get; set; } = string.Empty;
    
    public DateTime DataInicio { get; set; }
    
    public DateTime? DataConclusao { get; set; }
    
    public StatusPdi Status { get; set; }
    
    public string AreaDesenvolvimento { get; set; } = string.Empty;
    
    public int PrioridadeNivel { get; set; }
    
    public List<Acao> Acoes { get; set; } = [];
}

public enum StatusPdi
{
    NaoIniciado,
    EmAndamento,
    Concluido,
    Cancelado
}

public class Acao
{
    public int Id { get; set; }
    
    public int PdiId { get; set; }
    
    public string Descricao { get; set; } = string.Empty;
    
    public DateTime DataPrevista { get; set; }
    
    public DateTime? DataConclusao { get; set; }
    
    public bool Concluida { get; set; }
}
