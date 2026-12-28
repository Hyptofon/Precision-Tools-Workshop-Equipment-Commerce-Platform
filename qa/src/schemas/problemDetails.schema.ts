import { z } from 'zod';

/** RFC 7807 Problem Details contract returned by Torq.WebApi on errors. */
export const problemDetailsSchema = z
  .object({
    type: z.string().min(1),
    title: z.string().min(1),
    status: z.number().int().min(400).max(599),
    detail: z.string().optional(),
    errorCode: z.string().min(1),
    traceId: z.string().min(1),
    errors: z.record(z.array(z.string())).optional(),
  })
  .passthrough();

export type ProblemDetailsDto = z.infer<typeof problemDetailsSchema>;
