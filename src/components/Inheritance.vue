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

const programCode = `var jack = new Dog();
var cat = new Cat();

jack.Eat();
jack.Bark();
cat.Eat();
cat.Meow();`;

const incomingRecordCode = `public class IncomingRecord
{
    public string RecordId { get; set; } = "";
    public string SourceSystem { get; set; } = "";

    public string GetTrackingLabel()
    {
        return $"{RecordId} from {SourceSystem}";
    }
}`;

const labResultCode = `public class LabResult : IncomingRecord
{
    public string TestName { get; set; } = "";
}`;

const visitSummaryCode = `public class VisitSummary : IncomingRecord
{
    public string Department { get; set; } = "";
}`;

const recordsProgramCode = `var labResult = new LabResult
{
    RecordId = "LAB-101",
    SourceSystem = "Demo Lab",
    TestName = "Complete Blood Count"
};

var visitSummary = new VisitSummary
{
    RecordId = "VISIT-205",
    SourceSystem = "Demo Hospital",
    Department = "Emergency"
};

Console.WriteLine($"{labResult.GetTrackingLabel()} — {labResult.TestName}");
Console.WriteLine($"{visitSummary.GetTrackingLabel()} — {visitSummary.Department}");`;

const recordsOutput = `LAB-101 from Demo Lab — Complete Blood Count
VISIT-205 from Demo Hospital — Emergency`;
</script>

<template>
  <section>
    <h1>Inheritance</h1>
    <p>
      Inheritance lets one class use behavior defined in another class.
      <code>Animal</code> is the base class, and <code>Dog and Cat</code> is the
      derived class.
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
      <h2>Animal Class</h2>
      <p>
        The parent class is Animal with a function called <code>Eat()</code>.
        Each subclass (Dog and Cat) inherits this method.
      </p>
      <pre><code>{{ animalCode }}</code></pre>

      <h2>Dog Class</h2>
      <pre><code>{{ dogCode }}</code></pre>

      <h2>Cat Class</h2>
      <pre><code>{{ catCode }}</code></pre>

      <h2>Program.cs</h2>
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
      <h2>Tracking Incoming Health Records</h2>
      <p>
        A health information exchange may receive lab results and visit
        summaries from different systems. Both kinds of incoming records need
        the same tracking information.
      </p>

      <h3>IncomingRecord.cs</h3>
      <pre><code>{{ incomingRecordCode }}</code></pre>

      <h3>LabResult.cs</h3>
      <pre><code>{{ labResultCode }}</code></pre>

      <h3>VisitSummary.cs</h3>
      <pre><code>{{ visitSummaryCode }}</code></pre>

      <h3>Program.cs</h3>
      <pre><code>{{ recordsProgramCode }}</code></pre>

      <p>
        Both classes inherit <code>RecordId</code>, <code>SourceSystem</code>,
        and <code>GetTrackingLabel()</code> from <code>IncomingRecord</code>.
        <code>LabResult</code> adds <code>TestName</code>, and
        <code>VisitSummary</code> adds <code>Department</code>. If the tracking
        label format changes, you can update it once in the base class.
      </p>

      <h3>Console output</h3>
      <pre><code>{{ recordsOutput }}</code></pre>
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
