using System;
using System.Linq;
using OficinaMecanica.Domain.Enums;
using OficinaMecanica.Domain.Exceptions;

namespace OficinaMecanica.Domain.Entities;

public class OrdemServico
{
    public Guid Id { get; private set; }

    public Guid ClienteId { get; private set; }
    public Cliente Cliente { get; private set; } = null!;

    public Guid VeiculoId { get; private set; }
    public Veiculo Veiculo { get; private set; } = null!;

    public string Descricao { get; private set; } = null!;


    // Valor da mão de obra informado pelo mecânico
    // Valor cobrado pela mão de obra
    public decimal ValorMaoObra { get; private set; }


    // Peças e materiais utilizados na manutenção
    public List<OrdemServicoItem> Itens { get; private set; } = new();


    // Valor total da OS = mão de obra + peças
    public decimal ValorTotal => ValorMaoObra + Itens.Sum(i => i.ValorTotal);


    public StatusOrdemServico Status { get; private set; }

    public DateTime DataCriacao { get; private set; }

    public DateTime? DataEnvioAprovacao { get; private set; }

    public DateTime? DataConclusao { get; private set; }

    public DateTime? DataCancelamento { get; private set; }

    public string? MotivoCancelamento { get; private set; }

    public DateTime? DataReabertura { get; private set; }

    public string? MotivoReabertura { get; private set; }


    public Guid OficinaId { get; private set; }

    public Oficina Oficina { get; private set; } = null!;

    public Guid  MecanicoId { get; private set; }

    public Mecanico Mecanico { get; private set; }


    public ICollection<HistoricoOrdemServico> Historicos { get; private set; }
        = new List<HistoricoOrdemServico>();


    // Usado pelo Entity Framework
    public OrdemServico(
    Guid oficinaId,
    Guid clienteId,
    Guid veiculoId,
    Guid mecanicoId,
    string descricao,
    decimal valorMaoObra
)
    {
        Id = Guid.NewGuid();

        OficinaId = oficinaId;

        ClienteId = clienteId;

        VeiculoId = veiculoId;

        MecanicoId = mecanicoId;

        Descricao = descricao;

        ValorMaoObra = valorMaoObra;

        Status = StatusOrdemServico.Aberta;

        DataCriacao = DateTime.UtcNow;
    }


    public void AdicionarItem(OrdemServicoItem item)
    {
        // Mesma regra de editar/remover. Numa OS concluída o item não seria baixado
        // do estoque, mas seria "devolvido" ao reabrir, inflando o estoque.
        if (Status != StatusOrdemServico.Aberta)
            throw new RegraDominioException("Somente ordens abertas podem receber novos itens.");

        Itens.Add(item);
    }

    


    public OrdemServicoItem? ObterItem(Guid itemId)
    {
        return Itens.FirstOrDefault(i => i.Id == itemId);
  }


    public void AtualizarItem(
      Guid itemId,
      string descricao,
      int quantidade,
      decimal valorUnitario,
      Guid? pecaId = null)
    {
        if (Status != StatusOrdemServico.Aberta)
            throw new RegraDominioException("Somente ordens abertas podem ter itens editados.");

        var item = Itens.FirstOrDefault(i => i.Id == itemId)
            ?? throw new RegraDominioException("Item não encontrado.");

        item.Atualizar(
            descricao,
            quantidade,
            valorUnitario,
            pecaId
        );
    }

    public void RemoverItem(Guid itemId)
    {
        if (Status != StatusOrdemServico.Aberta)
            throw new RegraDominioException("Somente ordens abertas podem ter itens removidos.");

        var item = Itens.FirstOrDefault(i => i.Id == itemId)
            ?? throw new RegraDominioException("Item não encontrado.");

        Itens.Remove(item);
    }




    public void EnviarParaAprovacao()
    {
        if (Status != StatusOrdemServico.Aberta)
            throw new RegraDominioException("Somente ordens abertas podem ser enviadas para aprovação.");

        Status = StatusOrdemServico.AguardandoAprovacao;

        DataEnvioAprovacao = DateTime.UtcNow;
    }


    public void Aprovar()
    {
        if (Status != StatusOrdemServico.AguardandoAprovacao &&
            Status != StatusOrdemServico.Reaberta)
            throw new RegraDominioException("Somente ordens aguardando aprovação ou reabertas podem ser aprovadas.");

        Status = StatusOrdemServico.Aprovada;
    }


    public void Recusar()
    {
        if (Status != StatusOrdemServico.AguardandoAprovacao)
            throw new RegraDominioException("Somente ordens aguardando aprovação podem ser recusadas.");

        Status = StatusOrdemServico.Recusada;
    }


    public void Concluir()
    {
        if (Status != StatusOrdemServico.Aprovada &&
            Status != StatusOrdemServico.Reaberta)
            throw new RegraDominioException("Somente ordens aprovadas ou reabertas podem ser concluídas.");

        Status = StatusOrdemServico.Concluida;

        DataConclusao = DateTime.UtcNow;
    }


    public void Cancelar(string motivo)
    {
        if (Status == StatusOrdemServico.Concluida)
            throw new RegraDominioException("Não é possível cancelar uma ordem de serviço concluída.");

        if (Status == StatusOrdemServico.Cancelada)
            throw new RegraDominioException("A ordem de serviço já está cancelada.");

        if (string.IsNullOrWhiteSpace(motivo))
            throw new RegraDominioException("O motivo do cancelamento é obrigatório.");

        Status = StatusOrdemServico.Cancelada;

        MotivoCancelamento = motivo;

        DataCancelamento = DateTime.UtcNow;
    }


    public void Reabrir(string motivo)
    {
        if (Status != StatusOrdemServico.Concluida &&
        Status != StatusOrdemServico.Cancelada &&
        Status != StatusOrdemServico.Recusada)
        {
            throw new RegraDominioException("A ordem de serviço não pode ser reaberta.");
        }

        if (string.IsNullOrWhiteSpace(motivo))
            throw new RegraDominioException("O motivo da reabertura é obrigatório.");

        Status = StatusOrdemServico.Reaberta;

        MotivoReabertura = motivo;

        
        DataReabertura = DateTime.UtcNow;
    }

  
public void AtualizarDados(
    Guid clienteId,
    Guid veiculoId,
    Guid mecanicoId,
    string descricao,
    decimal valorMaoObra)
    {
        ClienteId = clienteId;
        VeiculoId = veiculoId;
        MecanicoId = mecanicoId;
        Descricao = descricao;
        ValorMaoObra = valorMaoObra;
    }


}