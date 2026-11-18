# About the data

Everything on the map comes from points on a flat plane. This page explains where the dots come from and why each one has its colour.

## What a dot is

Each dot is **one training example**: a point the network was taught together with its **correct answer**.

- Its **position** is the point's (x, y) location. The left edge is x = -1, the right edge is x = 1, the bottom is y = -1 and the top is y = 1.
- Its **fill colour** is the correct category that the teacher gave, not what the network thinks.
- Its **outline** is black when the network agrees with the teacher, and a thick **magenta ring** when it does not.

## Where the dots come from

The first 30 dots sit on a grid, with coordinates -0.9, -0.6, -0.3, 0.2, 0.5 and 0.8 on each axis. That would be 36 points, but the 6 in the lower-right corner are held back on purpose, so the corner is empty until you teach it.

Any point you click to correct a miss also becomes a dot.

## Why a dot is blue or orange

The rule for the first task is simple:

- **Orange (B)** when x + y is **above zero**. These points lie on the upper-right side of a diagonal line.
- **Blue (A)** otherwise, when x + y is zero or below. These lie on the lower-left side of that line.

The network is never told this rule. It only sees the dots and their colours, and has to work out the line for itself.

## Why a dot is green

Green (C) is optional and appears only after you press **Add the green corner**. The six held-back points in the lower-right corner become green. A point is in that corner when x - y is **above 1**, so it is far to the right and far down.

Before that, the network has never seen anything there, so it simply carries on the orange and blue boundary into the corner. That is a guess, not knowledge.

## The background colour

The background is not data. It is the network's current opinion, drawn by asking it about each of a 50 by 50 grid of positions. Comparing the background with the dots shows what it has learned and where it is wrong.

## Your own clicks

When you click to correct a miss, you choose the colour, so you are the teacher for that dot. It joins the remembered examples and can be replayed later.
