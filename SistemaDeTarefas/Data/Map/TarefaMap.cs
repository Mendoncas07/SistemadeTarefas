using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaDeTarefas.Models;

namespace SistemaDeTarefas.Data.Map
{
    public class TarefaMap : IEntityTypeConfiguration<TarefaModel>
    {
        public void Configure(EntityTypeBuilder<TarefaModel> builder)
        {
            builder.HasKey(x => x.PessoaId);
            builder.Property(x => x.Nome).IsRequired().HasMaxLength(255);
            builder.Property(x => x.Sobrenome).IsRequired().HasMaxLength();
            builder.Property(x => x.Idade).IsRequired().HasMaxLength(2);
            builder.Property(x => x.Profissao).IsRequired().HasMaxLength(255);
            
        }
    }
}
