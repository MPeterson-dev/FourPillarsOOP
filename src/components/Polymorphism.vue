<script setup>
import { ref } from "vue";

const selectedExample = ref(null);

const animalProgramCode = `Animal[] animals = { new Dog(), new Cat() };

foreach (Animal animal in animals)
{
    string sound = animal.Speak();
    // Dog returns "Woof!"
    // Cat returns "Meow!"
}`;

const animalCode = `public class Animal
{
    public virtual string Speak()
    {
        return "Animal sound";
    }
}`;

const dogAndCatCode = `public class Dog : Animal
{
    public override string Speak()
    {
        return "Woof!";
    }
}

public class Cat : Animal
{
    public override string Speak()
    {
        return "Meow!";
    }
}`;

const orderProgramCode = `IRestaurantOrder[] orders =
{
    new PickupOrder(),
    new DeliveryOrder()
};

foreach (IRestaurantOrder order in orders)
{
    string instructions = order.GetHandoffInstructions();
    // Pickup returns "Place the order on the pickup shelf."
    // Delivery returns "Hand the order to the delivery driver."
}`;

const orderInterfaceCode = `public interface IRestaurantOrder
{
    string GetHandoffInstructions();
}`;

const pickupOrderCode = `public class PickupOrder : IRestaurantOrder
{
    public string GetHandoffInstructions()
    {
        return "Place the order on the pickup shelf.";
    }
}`;

const deliveryOrderCode = `public class DeliveryOrder : IRestaurantOrder
{
    public string GetHandoffInstructions()
    {
        return "Hand the order to the delivery driver.";
    }
}`;
</script>

<template>
  <section>
    <h1>Polymorphism</h1>

    <p>
      <strong>Purpose:</strong> Polymorphism lets the calling code use the same
      method through a shared type. Each object provides its own behavior.
    </p>

    <div
      class="example-buttons"
      role="group"
      aria-label="Polymorphism examples"
    >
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
      <h2>Asking Animals to Speak</h2>

      <h3>Program Execution</h3>
      <pre><code>{{ animalProgramCode }}</code></pre>

      <h3>Animal Class</h3>
      <pre><code>{{ animalCode }}</code></pre>

      <h3>Dog and Cat Classes</h3>
      <pre><code>{{ dogAndCatCode }}</code></pre>

      <p>
        <code>virtual</code> allows derived classes to replace the base
        behavior. <code>override</code> supplies that replacement. The loop
        calls <code>animal.Speak()</code> each time. When the object is a
        <code>Dog</code>, C# runs the dog's version. When it is a
        <code>Cat</code>, C# runs the cat's version.
      </p>
    </div>

    <div v-else-if="selectedExample === 'complex'">
      <h2>Handing Off Restaurant Orders</h2>

      <h3>Program Execution</h3>
      <pre><code>{{ orderProgramCode }}</code></pre>

      <h3>IRestaurantOrder Interface</h3>
      <pre><code>{{ orderInterfaceCode }}</code></pre>

      <h3>PickupOrder Class</h3>
      <pre><code>{{ pickupOrderCode }}</code></pre>

      <h3>DeliveryOrder Class</h3>
      <pre><code>{{ deliveryOrderCode }}</code></pre>

      <p>
        The kitchen asks every order for its handoff instructions using
        <code>order.GetHandoffInstructions()</code>. A pickup order points staff
        to the shelf. A delivery order tells them to hand the food to the
        driver. You could add a curbside order that implements the same
        interface, and this loop could handle it with the same call.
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
