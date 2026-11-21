using DonationHub.Application.Common.Behaviors;
using FluentAssertions;
using FluentValidation;
using MediatR;

namespace DonationHub.UnitTests.Behaviors;

public class ValidationBehaviorTests
{
    public record TestRequest(string Name);

    [Fact]
    public async Task Handle_NoValidators_CallsNext()
    {
        // Arrange
        var behavior = new ValidationBehavior<TestRequest, string>(
            Enumerable.Empty<IValidator<TestRequest>>());

        var nextCalled = false;

        Task<string> Next(CancellationToken cancellationToken = default)
        {
            nextCalled = true;
            return Task.FromResult("Success");
        }

        // Act
        var result = await behavior.Handle(
            new TestRequest("Test"),
            Next,
            CancellationToken.None);

        // Assert
        result.Should().Be("Success");
        nextCalled.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_InvalidRequest_ThrowsValidationException()
    {
        // Arrange
        var validator = new InlineValidator<TestRequest>();

        validator.RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required.");

        var behavior = new ValidationBehavior<TestRequest, string>(
            new[] { validator });

        var nextCalled = false;

        Task<string> Next(CancellationToken cancellationToken = default)
        {
            nextCalled = true;
            return Task.FromResult("Success");
        }

        // Act
        var act = async () => await behavior.Handle(
            new TestRequest(""),
            Next,
            CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ValidationException>();
        nextCalled.Should().BeFalse();
    }
}