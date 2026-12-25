# How to use this window

This window lets you **watch a small neural network learn**. The network is built from scratch in this project, with no outside AI libraries. The big square is a picture of what the network believes right now.

## The picture

- The **coloured background** is the network's answer for every point on the plane. Blue means category A, orange means B, and green means C.
- A **paler** patch means the network is less sure. A strong colour means it is confident.
- Each **dot** is an example the network was taught. See **About data** in this menu for what the dots mean.
- A dot with a thick **magenta ring** is one the network now gets wrong.

## Network size

**Hidden neurons** is how many neurons sit between the input and the answer. More of them let the boundary bend in more ways. Change it with the up/down box before the first lesson, and the map shows a new, untrained network each time. After the first lesson the box is locked so nothing you taught is lost. **Start over** unlocks it again.

## Step 1: Teach the first task

Press **Teach two categories**. The map redraws every few epochs, so you can watch the boundary form. An epoch is one pass through all the examples. The log shows how many epochs it took and the final loss, which is the average error. Smaller is better.

## Step 2: Correct a miss

A miss is a place where you know the model is wrong. Pick the **correct category** in the drop-down, then **click the map** at that spot. The click becomes a new training example, and the network learns it by continuing from what it already knows, not by starting over.

- If the model already agrees with you there, the log says so and nothing is learned.
- A very confident wrong answer can take thousands of epochs to turn around. Use **Stop** if you don't want to wait.

## Step 3: Add a third category

Press **Add the green corner**. The network gets one more output and learns the lower-right corner as category C. Everything it already learned is kept as the starting point.

## Replay

Replay is how many **earlier examples are shown again** along with each new lesson.

- With replay at **0**, the network can overwrite what it knew. Watch for magenta rings on old dots.
- With a **higher replay**, it keeps old knowledge better, but each lesson takes longer.
- The replayed examples are **chosen again every epoch**, so over a lesson all the remembered examples get shown, not just the same few.
- Replay can be as high as 100. Values above the number of remembered examples simply use all of them.
- Rule of thumb from the tests: **0** forgets everything old, **10** keeps most of it but a few old dots may slip, and **100** (everything) keeps all of it.

## Saving and opening

**File > Save model** writes the network **and the examples it remembers** to a file. **File > Open model** brings both back, so you can carry on correcting misses or adding the green corner, with replay, in a later session.

Saving only the network would keep what it learned, but replay would have nothing to draw from, and corrections would start forgetting old knowledge again.

## Other controls

- The **loss** in the log is the average error. This window uses cross-entropy, which punishes a confident wrong answer heavily, so corrections are much quicker than with squared error.
- **Stop** ends the current lesson after the epoch in progress.
- **Start over** throws the network away and begins again with a new, untrained one.
- The line under the buttons shows how many examples are remembered for replay.

## The Forecast lab

The **Forecast lab** is the window the program opens with. It works on real prices instead of dots: it learns from a CSV of daily TSLA prices and predicts a later close. The **Options** menu opens the other labs, the original "Watch a network learn" window and the Image lab.

1. **Open prices** and choose the CSV. It needs Date and Close columns; Open, High, Low and Volume are used when present.
2. **Train** a model. Choose how far ahead to predict (next day, a week, or a month). **Start year** leaves out the oldest years; TSLA's earliest years were unusually wild, so try a later start and compare the scores. The older days (80% by default) are used for learning; the newest days are held back and never shown to the model.
3. **Read the score.** The chart draws the predicted close next to the actual close on the held-back days. The score compares the model with the lazy guess "no change". If the model does not beat it, it has learned nothing useful, and that is the usual result for stock prices, especially several weeks ahead.
4. **Teach a miss.** Pick one or more of the biggest misses, or press **Teach all listed**, and the model learns what really happened. Those days then stop being held back, because the model has seen them and can no longer be tested fairly on them. Replay shows some older days again alongside, so the model does not forget what it knew.
5. **Add a day** at the end of a trading day: enter that day's numbers. The day completes a lesson whose answer is now known (the lesson from one horizon earlier). First the model's honest miss on it is shown, then the model learns it. **Save prices** writes the file back out with the new day, so the next run starts from it.
6. **Save model** keeps the model; **Open model** loads it and tests it on the newest days of the current price file.

This is a teaching model, not investment advice.

