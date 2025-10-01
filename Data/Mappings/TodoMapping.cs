using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Todo.Models;

namespace Todo.Data.Mappings;

public class TodoMapping : IEntityTypeConfiguration<TodoModel>
{
    public void Configure(EntityTypeBuilder<TodoModel> builder)
    {
        builder.ToTable("Todo");

        builder.HasKey(x => x.Id);


        builder.Property(x => x.Id)
            .UseIdentityAlwaysColumn()
            .UseSerialColumn();

        builder.Property(x => x.Title)
            .HasColumnName("title")
            .HasColumnType("varchar")
            .HasMaxLength(160)
            .IsRequired(true);

        builder.Property(x => x.Done)
            .HasColumnName("done")
            .HasDefaultValue(false)
            .IsRequired(true);
        
        builder.Property(x => x.CreatedAt)
            .HasColumnName("createdAt")
            .HasColumnType("timestamptz")
            .HasDefaultValueSql("CURRENT_TIMESTAMP")
            .IsRequired();
    }
}