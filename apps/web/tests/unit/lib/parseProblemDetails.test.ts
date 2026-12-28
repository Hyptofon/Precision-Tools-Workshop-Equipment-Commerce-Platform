import { describe, expect, it } from "vitest";
import { parseProblemDetails } from "@/lib/http/parseProblemDetails";

describe("parseProblemDetails", () => {
  it("extracts errorCode, detail, and string field errors", async () => {
    const response = new Response(
      JSON.stringify({
        errorCode: "VALIDATION_ERROR",
        detail: "Input invalid.",
        errors: { email: ["Email is required."], mixed: ["Bad", 123] },
      }),
      { status: 400, headers: { "Content-Type": "application/problem+json" } },
    );

    const parsed = await parseProblemDetails(response);
    expect(parsed).toEqual({
      errorCode: "VALIDATION_ERROR",
      detail: "Input invalid.",
      fieldErrors: { email: ["Email is required."], mixed: ["Bad"] },
    });
  });

  it("returns nulls when response body is not JSON", async () => {
    const response = new Response("Bad Gateway", { status: 502 });

    const parsed = await parseProblemDetails(response);
    expect(parsed).toEqual({
      errorCode: null,
      detail: null,
      fieldErrors: null,
    });
  });
});
