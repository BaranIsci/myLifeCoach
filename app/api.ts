const BASE_URL = process.env.EXPO_PUBLIC_API_BASE_URL ?? 'http://localhost:5126';
const API_KEY = process.env.EXPO_PUBLIC_API_KEY ?? '';

export async function askCoach(question: string): Promise<string> {
  const response = await fetch(`${BASE_URL}/api/coach/ask`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      ...(API_KEY ? { 'X-Api-Key': API_KEY } : {}),
    },
    body: JSON.stringify({ question }),
  });

  if (!response.ok) {
    const text = await response.text();
    throw new Error(`İstek başarısız (${response.status}): ${text}`);
  }

  const data = (await response.json()) as { answer: string };
  return data.answer;
}
