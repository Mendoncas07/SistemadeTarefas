using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaDeTarefas.Models;

namespace SistemaDeTarefas.Data.Map
{
    public class UsuarioMap : IEntityTypeConfiguration<UsuarioModel>
    {
        public void Configure(EntityTypeBuilder<UsuarioModel> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome).IsRequired().HasMaxLength(255);
            builder.Property(x => x.Sobrenome).IsRequired().HasMaxLength(155);
            builder.Property(x => x.Idade).IsRequired().HasMaxLength(2);
            builder.Property(x => x.Profissao).IsRequired().HasMaxLength(255);
        }
    }
}
