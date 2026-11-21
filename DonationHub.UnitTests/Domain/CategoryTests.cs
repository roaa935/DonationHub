using DonationHub.Domain.Entities;
using FluentAssertions;

namespace DonationHub.UnitTests.Domain;

public class CategoryTests
{
    private static readonly DateTime Now =
        new(2026, 11, 21, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Create_ValidData_CreatesCategory()
    {
        // Act
        var category = Category.Create(
            "  تصنيف  ",
            "  Category  ",
            "  وصف  ",
            "  Description  ",
            Now);

        // Assert
        category.NameAr.Should().Be("تصنيف");
        category.NameEn.Should().Be("Category");
        category.DescriptionAr.Should().Be("وصف");
        category.DescriptionEn.Should().Be("Description");
        category.CreatedAt.Should().Be(Now);
    }

    [Fact]
    public void Create_EmptyArabicName_ThrowsArgumentException()
    {
        // Act
        var act = () => Category.Create(
            "",
            "Category",
            "وصف",
            "Description",
            Now);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_NameExceedsMaximumLength_ThrowsArgumentException()
    {
        // Arrange
        var longName = new string('A', 101);

        // Act
        var act = () => Category.Create(
            "تصنيف",
            longName,
            "وصف",
            "Description",
            Now);

        // Assert
        act.Should().Throw<ArgumentException>();
    }
}