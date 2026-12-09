<script setup>
import { ref } from "vue";

const selectedExample = ref(null);

const giftCardProgramCode = `var giftCard = new GiftCard();

giftCard.AddFunds(25m);

bool firstPurchase = giftCard.TrySpend(10m);  // true
bool secondPurchase = giftCard.TrySpend(20m); // false

decimal remaining = giftCard.Balance;        // 15`;

const giftCardCode = `public class GiftCard
{
    public decimal Balance { get; private set; }

    public void AddFunds(decimal amount)
    {
        if (amount <= 0)
        {
            throw new System.ArgumentOutOfRangeException(nameof(amount));
        }

        Balance += amount;
    }

    public bool TrySpend(decimal amount)
    {
        if (amount <= 0 || amount > Balance)
        {
            return false;
        }

        Balance -= amount;
        return true;
    }
}`;

const orderProgramCode = `var order = new RestaurantOrder();

bool readyTooEarly = order.TryMarkReady(); // false
bool started = order.TryStartPreparing();  // true
bool markedReady = order.TryMarkReady();   // true

OrderStatus status = order.Status;         // Ready`;

const orderStatusCode = `public enum OrderStatus
{
    Placed,
    Preparing,
    Ready
}`;

const restaurantOrderCode = `public class RestaurantOrder
{
    public OrderStatus Status { get; private set; } = OrderStatus.Placed;

    public bool TryStartPreparing()
    {
        if (Status != OrderStatus.Placed)
        {
            return false;
        }

        Status = OrderStatus.Preparing;
        return true;
    }

    public bool TryMarkReady()
    {
        if (Status != OrderStatus.Preparing)
        {
            return false;
        }

        Status = OrderStatus.Ready;
        return true;
    }
}`;
</script>

<template>
  <section>
    <h1>Encapsulation</h1>

    <p>
      <strong>Purpose:</strong> Encapsulation lets an object control how its
      data changes. The class provides methods that check its rules before
      updating that data.
    </p>

    <div
      class="example-buttons"
      role="group"
      aria-label="Encapsulation examples"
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
      <h2>Spending a Gift Card Balance</h2>

      <h3>Program Execution</h3>
      <pre><code>{{ giftCardProgramCode }}</code></pre>

      <h3>GiftCard Class</h3>
      <pre><code>{{ giftCardCode }}</code></pre>

      <p>
        The public <code>get</code> lets callers read the balance. The
        <code>private set</code> gives the gift card control over changes. After
        the first purchase, the card has $15 left.
        <code>TrySpend(20m)</code> returns <code>false</code> and leaves the
        balance at $15.
      </p>
    </div>

    <div v-else-if="selectedExample === 'complex'">
      <h2>Updating a Restaurant Order</h2>

      <h3>Program Execution</h3>
      <pre><code>{{ orderProgramCode }}</code></pre>

      <h3>OrderStatus Enum</h3>
      <pre><code>{{ orderStatusCode }}</code></pre>

      <h3>RestaurantOrder Class</h3>
      <pre><code>{{ restaurantOrderCode }}</code></pre>

      <p>
        A restaurant order starts as <code>Placed</code>. The first call to
        <code>TryMarkReady()</code> returns <code>false</code> because the
        kitchen hasn't started preparing it. Once the order is
        <code>Preparing</code>, the class allows it to move to
        <code>Ready</code>.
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
