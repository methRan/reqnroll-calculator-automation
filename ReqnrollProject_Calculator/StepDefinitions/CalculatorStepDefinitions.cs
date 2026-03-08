using NUnit.Framework;

namespace ReqnrollProject_Calculator.StepDefinitions
{
    [Binding]
    public sealed class CalculatorStepDefinitions
    {
        public Calculator calculator = new Calculator();
        public int ActualResults;
     
        [Given("the first number is {int}")]
        public void GivenTheFirstNumberIs(int firstNumber)
        {
           calculator.FirstNumber = firstNumber;

        }

        [Given("the second number is {int}")]
        public void GivenTheSecondNumberIs(int secondNumber)
        {
           calculator.SecondNumber = secondNumber;
        }

        [When("the two numbers are added")]
        public void WhenTheTwoNumbersAreAdded()
        {
            ActualResults = calculator.Addition();

        }

        [Then("the result should be {int}")]
        public void ThenTheResultShouldBe(int expectedResult)
        {
           Assert.That(ActualResults, Is.EqualTo(expectedResult));
        }

           

        [When("the two numbers are substacted")]
        public void WhenTheTwoNumbersAreSubstacted()
        {
            ActualResults = calculator.Subtraction();
        }

        [When("the two numbers are divided")]
        public void WhenTheTwoNumbersAreDivided()
        {
            ActualResults = calculator.Division();
        }

        [When("the two numbers are multiplied")]
        public void WhenTheTwoNumbersAreMultiplied()
        {
            ActualResults = calculator.Multipliction(); 
        }

    }
}
