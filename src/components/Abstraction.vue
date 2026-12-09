<script setup>
import { ref } from "vue";

const selectedExample = ref(null);

const restaurantProgramCode = `var customer = new Customer();
var restaurant = new Restaurant();

string confirmation = customer.OrderFood(restaurant, "Cheeseburger");
// confirmation contains "Cheeseburger is ready."`;

const customerCode = `public class Customer
{
    public string OrderFood(Restaurant restaurant, string food)
    {
        return restaurant.PrepareFood(food);
    }
}`;

const restaurantCode = `public class Restaurant
{
    public string PrepareFood(string food)
    {
        return food == "Cheeseburger"
            ? "Cheeseburger is ready."
            : "That item is not on the menu.";
    }
}`;

const labProgramCode = `ILabResultProvider labResults = new SampleLabResultProvider();

string result = labResults.GetLabResult("P-101");
// result contains "John Doe | Blood type: O positive"`;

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
</script>

<template>
  <section>
    <h1>Abstraction</h1>

    <p>
      <strong>Purpose:</strong> Abstraction lets the calling code ask for what
      it needs while leaving the details to the method. A customer orders a
      cheeseburger, and the restaurant handles how to prepare it.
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
      <h2>Ordering Food</h2>

      <h3>Program Execution</h3>
      <pre><code>{{ restaurantProgramCode }}</code></pre>

      <h3>Customer Class</h3>
      <pre><code>{{ customerCode }}</code></pre>

      <h3>Restaurant Class</h3>
      <pre><code>{{ restaurantCode }}</code></pre>

      <p>
        <code>OrderFood()</code> passes the request to the restaurant. In this
        demo, the restaurant checks its menu and returns a message. If you later
        add a kitchen queue inside <code>PrepareFood()</code>, the program can
        still place an order with the same
        <code>customer.OrderFood(restaurant, "Cheeseburger")</code> call.
      </p>
    </div>

    <div v-else-if="selectedExample === 'complex'">
      <h2>Looking Up a Lab Result</h2>

      <h3>Program Execution</h3>
      <pre><code>{{ labProgramCode }}</code></pre>

      <h3>ILabResultProvider Interface</h3>
      <pre><code>{{ interfaceCode }}</code></pre>

      <h3>SampleLabResultProvider Class</h3>
      <pre><code>{{ providerCode }}</code></pre>

      <p>
        The caller gives <code>GetLabResult()</code> a patient ID and gets a
        result back as text. The interface defines that contract, and the
        provider decides how to find the result. If you switch from sample data
        to a lab API, you can use a different provider and keep the same
        <code>GetLabResult("P-101")</code> call.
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
