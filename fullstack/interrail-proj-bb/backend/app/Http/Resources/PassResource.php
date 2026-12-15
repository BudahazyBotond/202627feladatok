<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

class PassResource extends JsonResource
{
    /**
     * Transform the resource into an array.
     *
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            "id" => $this->id,
            "scope" => $this->scope,
            "country_id" => $this->country_id,
            "pass_type" => $this->pass_type,
            "travel_days" => $this->travel_days,
            "validity_months" => $this->validity_months,
            "description" => $this->description,
            "image" => $this->image,
            "country" => new CountryResource($this->whenLoaded("country")),
            "prices" => PriceResource::collection($this->whenLoaded("prices")),
        ];
    }
}
