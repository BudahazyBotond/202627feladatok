<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

class PriceResource extends JsonResource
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
            "pass_id" => $this->pass_id,
            "travel_class" => $this->travel_class,
            "age_group" => $this->age_group,
            "price" => $this->price,
            "pass" => new PassResource($this->whenLoaded("pass")),
        ];
    }
}
