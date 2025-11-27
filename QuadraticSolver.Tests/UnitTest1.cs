using System;
using Xunit;
using QuadraticSolver;

namespace QuadraticSolver.Tests
{
    public class QuadraticTests
    {
        [Fact]
        public void Solve_ThrowsException_WhenAIsZero()
        {
            Assert.Throws<ArgumentException>(() => 
                QuadraticEquation.Solve(0, 2, 3));
        }

        [Theory]
        [InlineData(1, 0, 1)]  // No real roots (delta < 0)
        [InlineData(2, 4, 5)]
        public void Solve_ReturnsNoRoots_WhenDeltaIsNegative(
            double a, double b, double c)
        {
            var result = QuadraticEquation.Solve(a, b, c);

            Assert.Empty(result);
        }

        [Theory]
        [InlineData(1, 2, 1, -1)]  // One real root
        [InlineData(4, 4, 1, -0.5)]
        public void Solve_ReturnsOneRoot_WhenDeltaIsZero(
            double a, double b, double c, double expected)
        {
            var result = QuadraticEquation.Solve(a, b, c);

            Assert.Single(result);
            Assert.Equal(expected, result[0], 5);
        }

        [Theory]
        [InlineData(1, -3, 2, 1, 2)]
        [InlineData(1, 0, -4, -2, 2)]
        public void Solve_ReturnsTwoRoots_WhenDeltaIsPositive(
            double a, double b, double c, double x1, double x2)
        {
            var result = QuadraticEquation.Solve(a, b, c);

            Assert.Equal(2, result.Length);
            Assert.Contains(x1, result);
            Assert.Contains(x2, result);
        }
    }
}

