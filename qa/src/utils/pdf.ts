import pdfParse from 'pdf-parse/lib/pdf-parse.js';

/**
 * Extracts normalized plain text from a PDF binary buffer using pure-JS `pdf-parse` v1.
 * Importing `lib/pdf-parse.js` directly skips the package's `index.js` debug self-test.
 */
export async function extractPdfText(buffer: Buffer): Promise<string> {
  const result = await pdfParse(buffer);
  return result.text.replace(/\s+/g, ' ').trim();
}
