namespace AdventOfCode2026.Tests;

public class Day01Tests
{
    [Test]
    public async Task Part1()
    {
        // Arrange
        var input = """
                    57
                    57
                    55
                    57
                    76
                    78
                    57
                    45
                    43
                    78
                    43
                    76
                    43
                    78
                    57
                    45
                    57
                    76
                    43
                    43
                    76
                    """;
        var systemUnderTest = new Day01(input);

        // Act
        var result = await systemUnderTest.Solve_1();

        // Assert
        await Assert.That(result).IsEqualTo("186276");
    }

    [Test]
    public async Task Part2()
    {
        // Arrange
        var input = """
                    57
                    57
                    55
                    57
                    76
                    78
                    57
                    45
                    43
                    78
                    43
                    76
                    43
                    78
                    57
                    45
                    57
                    76
                    43
                    43
                    76
                    """;
        var systemUnderTest = new Day01(input);

        // Act
        var result = await systemUnderTest.Solve_2();

        // Assert
        await Assert.That(result).IsEqualTo("193050");
    }
}
