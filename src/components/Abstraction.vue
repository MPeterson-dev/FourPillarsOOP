<script setup>
import { ref } from "vue";

const selectedExample = ref(null);

const coffeeMachineCode = `public class CoffeeMachine
{
    public void MakeCoffee()
    {
        HeatWater();
        Console.WriteLine("Coffee is ready.");
    }

    private void HeatWater()
    {
        Console.WriteLine("Heating water...");
    }
}`;

const coffeeProgramCode = `var machine = new CoffeeMachine();
machine.MakeCoffee();`;

const coffeeOutput = `Heating water...
Coffee is ready.`;

const interfaceCode = `public interface ILabResultProvider
{
    string GetLabResult(string patientId);
}`;

const providerCode = `public class SampleLabResultProvider : ILabResultProvider
{
    public string GetLabResult(string patientId)
    {
        if (patientId == "P-101")
        {
            return "John Doe | Blood type: O positive";
        }

        return "No lab result found.";
    }
}`;

const labProgramCode = `ILabResultProvider labResults = new SampleLabResultProvider();

string result = labResults.GetLabResult("P-101");
Console.WriteLine(result);`;
</script>

<template>
  <section>
    <h1>Abstraction</h1>
    <p>
      Abstraction simplifies a complex system by hiding implementation details
      and exposing only the essential features needed to use it. It lets
      programmers work at different levels of detail, such as calling a function
      without needing to know how its code works.
    </p>
    <p>
      <strong>Purpose:</strong> Abstraction gives callers a simple way to use a
      feature while hiding the details of how it works. The caller needs to know
      what to ask for, what to provide, and what to expect back.
    </p>
    <div class="example-buttons" role="group" aria-label="Abstraction examples">
      <button
        type="button"
        :aria-pressed="selectedExample === 'simple'"
        @click="selectedExample = 'simple'"
      >
        Simple
      </button>

      <button
        type="button"
        :aria-pressed="selectedExample === 'complex'"
        @click="selectedExample = 'complex'"
      >
        More Complex
      </button>
    </div>

    <div v-if="selectedExample === 'simple'">
      <h2>Making Coffee</h2>
      <p>
        The caller asks the machine to make coffee with
        <code>MakeCoffee()</code>. The machine handles the steps, including
        heating the water.
      </p>

      <h3>CoffeeMachine.cs</h3>
      <pre><code>{{ coffeeMachineCode }}</code></pre>

      <h3>Program.cs</h3>
      <pre><code>{{ coffeeProgramCode }}</code></pre>

      <h3>Console output</h3>
      <pre><code>{{ coffeeOutput }}</code></pre>
    </div>

    <div v-else-if="selectedExample === 'complex'">
      <h2>Looking Up a Lab Result</h2>
      <p>
        A chart screen can ask for a lab result by patient ID. The interface
        defines what the screen can ask for, and the provider handles the
        lookup.
      </p>

      <h3>ILabResultProvider.cs</h3>
      <pre><code>{{ interfaceCode }}</code></pre>

      <h3>SampleLabResultProvider.cs</h3>
      <pre><code>{{ providerCode }}</code></pre>

      <h3>Program.cs</h3>
      <pre><code>{{ labProgramCode }}</code></pre>

      <h3>Console output</h3>
      <pre><code>John Doe | Blood type: O positive</code></pre>

      <p>
        If you later use a provider that calls a lab API, the caller can still
        ask for the result with <code>GetLabResult("P-101")</code>.
      </p>
    </div>
  </section>
</template>

<style scoped>
.example-buttons {
  display: grid;
  gap: 0.5rem;
  width: min(100%, 220px);
  margin: 0 auto 1rem;
}

.example-buttons button {
  padding: 0.65rem;
  border: 1px solid #bbded0;
  border-radius: 6px;
  background: #f0faf6;
  color: #183c31;
  font: inherit;
  text-align: center;
  cursor: pointer;
}

.example-buttons button[aria-pressed="true"] {
  background: #17634b;
  color: white;
}
</style>
