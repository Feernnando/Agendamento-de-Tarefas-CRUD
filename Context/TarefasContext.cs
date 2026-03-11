using Microsoft.EntityFrameworkCore;
using DESAFIO___AGENDAMENTO_DE_TAREFAS_EF.Models;

namespace DESAFIO___AGENDAMENTO_DE_TAREFAS_EF.Context
{
    public class TarefasContext : DbContext
    {
        public TarefasContext(DbContextOptions<TarefasContext> options) : base(options)
        {
        }

        public DbSet<Tarefa> Tarefas { get; set; }

    }
}