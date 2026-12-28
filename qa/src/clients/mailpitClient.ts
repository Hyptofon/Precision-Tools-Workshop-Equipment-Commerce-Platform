import { z } from 'zod';
import { qaEnv } from '../config/env';

const mailpitMessageSchema = z.object({
  ID: z.string(),
  Subject: z.string(),
  To: z.array(z.object({ Address: z.string() })).default([]),
  Snippet: z.string().optional(),
});

const mailpitListResponseSchema = z.object({
  total: z.number(),
  messages: z.array(mailpitMessageSchema),
});

export type MailpitMessage = z.infer<typeof mailpitMessageSchema>;

/** Mailpit HTTP API client with deterministic polling for real SMTP email assertions. */
export class MailpitClient {
  constructor(private readonly baseUrl: string = qaEnv.mailpitApiUrl) {}

  async listMessages(): Promise<MailpitMessage[]> {
    const response = await fetch(`${this.baseUrl}/api/v1/messages`);
    if (!response.ok) {
      throw new Error(`Mailpit listMessages failed with HTTP ${response.status}`);
    }
    const parsed = mailpitListResponseSchema.parse(await response.json());
    return parsed.messages;
  }

  /**
   * Polls Mailpit until a message matching `recipient` and `subjectIncludes` arrives.
   * Uses bounded retries with short interval instead of blind fixed sleeps.
   */
  async waitForMessage(
    recipient: string,
    subjectIncludes: string,
    timeoutMs: number = 10_000,
    intervalMs: number = 250,
  ): Promise<MailpitMessage> {
    const normalizedRecipient = recipient.toLowerCase();
    const deadline = Date.now() + timeoutMs;
    let lastMessages: MailpitMessage[] = [];

    while (Date.now() < deadline) {
      lastMessages = await this.listMessages();
      const match = lastMessages.find(
        (msg) =>
          msg.To.some((to) => to.Address.toLowerCase() === normalizedRecipient) &&
          msg.Subject.includes(subjectIncludes),
      );
      if (match) {
        return match;
      }
      await new Promise((resolve) => setTimeout(resolve, intervalMs));
    }

    throw new Error(
      `Timed out after ${timeoutMs}ms waiting for email to "${recipient}" with subject containing "${subjectIncludes}". Seen: ${lastMessages.map((m) => `${m.Subject}`).join(' | ')}`,
    );
  }
}
