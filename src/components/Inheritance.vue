<script setup>
import { ref } from "vue";

const selectedExample = ref(null);

const animalCode = `public class Animal
{
    public void Eat()
    {
        Console.WriteLine("The animal is eating.");
    }
}`;

const dogCode = `public class Dog : Animal
{
    public void Bark()
    {
        Console.WriteLine("Woof!");
    }
}`;

const catCode = `public class Cat : Animal
{
    public void Meow()
    {
        Console.WriteLine("Meow!");
    }
}`;

const programCode = `var dog = new Dog();
var cat = new Cat();

dog.Eat();
dog.Bark();
cat.Eat();
cat.Meow();`;

const patientVisitCode = `public class PatientVisit
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string ReasonForVisit { get; set; } = "";

    public string GetVisitSummary()
    {
        return $"{FirstName} {LastName} is here for {ReasonForVisit}.";
    }
}`;

const johnDoeVisitCode = `public class JohnDoeVisit : PatientVisit
{
    public JohnDoeVisit()
    {
        FirstName = "John";
        LastName = "Doe";
        ReasonForVisit = "an annual checkup";
    }
}`;

const janeDoeVisitCode = `public class JaneDoeVisit : PatientVisit
{
    public JaneDoeVisit()
    {
        FirstName = "Jane";
        LastName = "Doe";
        ReasonForVisit = "a follow-up appointment";
    }
}`;

const visitProgramCode = `var johnVisit = new JohnDoeVisit();
var janeVisit = new JaneDoeVisit();

Console.WriteLine(johnVisit.GetVisitSummary());
Console.WriteLine(janeVisit.GetVisitSummary());`;

const visitOutput = `John Doe is here for an annual checkup.
Jane Doe is here for a follow-up appointment.`;
</script>

<template>
  <section>
    <h1>Inheritance</h1>
    <p>
      Inheritance lets one class use behavior defined in another class.
      <code>Animal</code> is the base class, and <code>Dog and Cat</code> is the
      derived class.
    </p>
    <p>
      <strong>Purpose:</strong> Lets related classes share properties and
      methods from a base class. Each derived class can reuse that code and add
      its own behavior.
    </p>

    <div class="example-buttons" aria-label="Inheritance examples">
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
      <h2>Animal Class (Base Class)</h2>
      <p>
        The parent class is Animal with a function called <code>Eat()</code>.
        Each subclass (Dog and Cat) inherits this method.
      </p>
      <pre><code>{{ animalCode }}</code></pre>

      <h2>Dog Class (Derived Class)</h2>
      <pre><code>{{ dogCode }}</code></pre>

      <h2>Cat Class (Derived Class)</h2>
      <pre><code>{{ catCode }}</code></pre>

      <h2>Program Execution</h2>
      <pre><code>{{ programCode }}</code></pre>

      <p>
        Every class that inherits from Animal can use its public Eat() method.
        Dog and Cat share that behavior from one definition in Animal. Each
        class also adds its own behavior. A dog can Bark(), and a cat can
        Meow().
      </p>

      <h2>Console output</h2>
      <pre><code>The animal is eating. Woof! The animal is eating. Meow!</code></pre>
    </div>

    <div v-else-if="selectedExample === 'complex'">
      <h2>Patient Visits</h2>
      <p>
        John Doe and Jane Doe are visiting the same clinic for different
        reasons. Both visits use the same properties and summary method.
      </p>

      <h3>PatientVisit Class</h3>
      <pre><code>{{ patientVisitCode }}</code></pre>

      <h3>JohnDoeVisit Class</h3>
      <pre><code>{{ johnDoeVisitCode }}</code></pre>

      <h3>JaneDoeVisit Class</h3>
      <pre><code>{{ janeDoeVisitCode }}</code></pre>

      <h3>Program Execution</h3>
      <pre><code>{{ visitProgramCode }}</code></pre>

      <p>
        Both derived classes inherit <code>FirstName</code>,
        <code>LastName</code>, <code>ReasonForVisit</code>, and
        <code>GetVisitSummary()</code> from <code>PatientVisit</code>. The same
        method reads the values from whichever visit calls it.
      </p>

      <h3>Console output</h3>
      <pre><code>{{ visitOutput }}</code></pre>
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
