import type { LyricLine, LyricWord } from '$requests/lyrics';

/** `<mm:ss.xx>` inside a line: enhanced LRC, where the words have times of their own. */
export const WORD_STAMP = /<(?:(\d+):)?(\d{1,2}):(\d{1,2})(?:[.:](\d{1,3}))?>/g;

/** The seconds an LRC stamp stands for, from a match of its hours, minutes, seconds and fraction. */
export function stampSeconds(match: RegExpMatchArray): number {
	const [, hours, minutes, secs, fraction = ''] = match;
	const part = fraction ? Number(fraction) / 10 ** fraction.length : 0;
	return Number(hours ?? 0) * 3600 + Number(minutes) * 60 + Number(secs) + part;
}

/**
 * Takes the word stamps out of a line's text and keeps them as `words`.
 *
 * A stamp ends the word before it and starts the one after, so `<1>two <2><3>words<4>` is
 * two words with a breath between them. The last word of a file that does not say where it
 * ends is sung all at once.
 */
export function readWords(line: LyricLine): LyricLine {
	const stamps = [...line.text.matchAll(WORD_STAMP)];
	if (!stamps.length) return line;

	const words: LyricWord[] = [];
	const add = (text: string, at: number, until: number) => {
		if (text.trim()) words.push({ at, until, text });
		// the space of `one<1> <2>two` belongs to the word before it, or the two run together
		else if (words.length) words[words.length - 1].text += text;
	};

	const times = stamps.map(stampSeconds);
	// anything before the first stamp starts with the line
	add(line.text.slice(0, stamps[0].index), line.at ?? times[0], times[0]);
	stamps.forEach((stamp, i) =>
		add(
			line.text.slice(stamp.index + stamp[0].length, stamps[i + 1]?.index),
			times[i],
			times[i + 1] ?? times[i]
		)
	);

	const text = words.map((word) => word.text).join('').trim();
	// a line with no time of its own is never the one being sung, so its words need none
	return line.at === null || !words.length ? { at: line.at, text } : { at: line.at, text, words };
}

/** How much of a word has been sung by `seconds`, from 0 to 1. */
export function sungShare(word: LyricWord, seconds: number): number {
	if (seconds < word.at) return 0;
	return seconds >= word.until ? 1 : (seconds - word.at) / (word.until - word.at);
}

/**
 * Index of the line being sung at `seconds`, or -1 before the first one.
 *
 * Binary search, because this runs on every animation frame: a linear scan of a
 * 120-line song is 120 comparisons sixty times a second for no reason.
 *
 * -1 is a real state, not a failure — the intro, before anybody sings — and it renders
 * as nothing highlighted rather than as line zero highlighted.
 */
export function activeIndexAt(lines: LyricLine[], seconds: number): number {
	let low = 0;
	let high = lines.length - 1;
	let found = -1;

	while (low <= high) {
		const middle = (low + high) >> 1;
		const at = lines[middle].at;

		// An untimed line among timed ones cannot be sung at any particular moment; treat it
		// as behind us so the search keeps moving rather than stalling on it.
		if (at === null || at <= seconds) {
			found = middle;
			low = middle + 1;
		} else {
			high = middle - 1;
		}
	}

	return found;
}
